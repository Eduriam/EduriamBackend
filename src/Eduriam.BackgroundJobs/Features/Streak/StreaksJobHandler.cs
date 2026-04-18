using System.Text.Json;
using System.Text.Json.Serialization;
using Dapper;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Streak;

internal static class StreaksJobHandler
{
    private const int ShopItemTypeStreakFreeze = 0;
    private const int AchievementTypeStreakDays = 3;

    private static readonly JsonSerializerOptions PayloadJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public static async Task RunAsync(NpgsqlConnection connection, CancellationToken cancellationToken)
    {
        const string listUsers = """
            SELECT u."Id", u."Streak", u."StreakTimeZoneId", u."LastStreakLocalActivityDate"
            FROM "AspNetUsers" u
            WHERE u."Streak" > 0 AND u."LastStreakLocalActivityDate" IS NOT NULL
            """;

        var users = (await connection.QueryAsync<UserStreakRow>(new CommandDefinition(listUsers, cancellationToken: cancellationToken)))
            .ToList();

        foreach (var user in users)
        {
            var tz = ResolveTimeZone(user.StreakTimeZoneId);
            var localToday = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, tz));
            var localYesterday = localToday.AddDays(-1);
            var last = user.LastStreakLocalActivityDate;

            if (last >= localYesterday)
                continue;

            await ProcessUserAsync(connection, user, last, localYesterday, cancellationToken);
        }
    }

    private static async Task ProcessUserAsync(NpgsqlConnection connection,UserStreakRow user, DateOnly last,
        DateOnly localYesterday, CancellationToken cancellationToken)
    {
        await using var tx = await connection.BeginTransactionAsync(cancellationToken);
        var currentLast = last;
        var streak = user.Streak;

        while (currentLast < localYesterday)
        {
            var freezeId = await connection.QueryFirstOrDefaultAsync<int?>(
                new CommandDefinition(
                    """
                    SELECT usi."Id"
                    FROM "UserShopItems" usi
                    INNER JOIN "ShopItems" si ON si."Id" = usi."ShopItemId"
                    WHERE usi."UserId" = @UserId AND usi."ConsumedAt" IS NULL AND si."Type" = @StreakFreezeType
                    ORDER BY usi."Id"
                    LIMIT 1
                    """,
                    new { UserId = user.Id, StreakFreezeType = ShopItemTypeStreakFreeze },
                    transaction: tx,
                    cancellationToken: cancellationToken));

            if (!freezeId.HasValue)
            {
                await connection.ExecuteAsync(
                    new CommandDefinition(
                        """
                        UPDATE "AspNetUsers"
                        SET "Streak" = 0, "LastStreakLocalActivityDate" = NULL
                        WHERE "Id" = @UserId
                        """,
                        new { UserId = user.Id },
                        transaction: tx,
                        cancellationToken: cancellationToken));

                var lostPayload = JsonSerializer.Serialize(new { previousStreakDays = streak }, PayloadJsonOptions);
                await InsertNoticeAsync(connection, tx, user.Id, "STREAK_LOST", lostPayload, cancellationToken);
                await UpsertStreakDaysAchievementAsync(connection, tx, user.Id, 0, cancellationToken);
                await tx.CommitAsync(cancellationToken);
                return;
            }

            var unconsumedBefore = await connection.ExecuteScalarAsync<int>(
                new CommandDefinition(
                    """
                    SELECT COUNT(*)::int
                    FROM "UserShopItems" usi
                    INNER JOIN "ShopItems" si ON si."Id" = usi."ShopItemId"
                    WHERE usi."UserId" = @UserId AND usi."ConsumedAt" IS NULL AND si."Type" = @StreakFreezeType
                    """,
                    new { UserId = user.Id, StreakFreezeType = ShopItemTypeStreakFreeze },
                    transaction: tx,
                    cancellationToken: cancellationToken));

            var utcNow = DateTime.UtcNow;
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """UPDATE "UserShopItems" SET "ConsumedAt" = @Utc WHERE "Id" = @Id""",
                    new { Utc = utcNow, Id = freezeId.Value },
                    transaction: tx,
                    cancellationToken: cancellationToken));

            currentLast = currentLast.AddDays(1);
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    UPDATE "AspNetUsers"
                    SET "LastStreakLocalActivityDate" = @Last::date
                    WHERE "Id" = @UserId
                    """,
                    new { Last = currentLast, UserId = user.Id },
                    transaction: tx,
                    cancellationToken: cancellationToken));

            var freezesLeft = unconsumedBefore - 1;
            var savedPayload = JsonSerializer.Serialize(new { streakDays = streak, freezesLeft }, PayloadJsonOptions);
            await InsertNoticeAsync(connection, tx, user.Id, "STREAK_SAVED", savedPayload, cancellationToken);
        }

        await tx.CommitAsync(cancellationToken);
    }

    private static Task InsertNoticeAsync(NpgsqlConnection connection, NpgsqlTransaction tx, int userId, string type,
        string payloadJson, CancellationToken cancellationToken) =>
        connection.ExecuteAsync(
            new CommandDefinition(
                """
                INSERT INTO "UserNotices" ("UserId", "Type", "PayloadJson", "CreatedAt")
                VALUES (@UserId, @Type, CAST(@PayloadJson AS jsonb), @CreatedAt)
                """,
                new { UserId = userId, Type = type, PayloadJson = payloadJson, CreatedAt = DateTime.UtcNow },
                transaction: tx,
                cancellationToken: cancellationToken));

    private static Task UpsertStreakDaysAchievementAsync(NpgsqlConnection connection, NpgsqlTransaction tx, int userId,
        int streakValue, CancellationToken cancellationToken) =>
        connection.ExecuteAsync(
            new CommandDefinition(
                """
                INSERT INTO "UserAchievements" ("UserId", "AchievementId", "CurrentValue")
                SELECT @UserId, a."Id", @Streak
                FROM "Achievements" a
                WHERE a."Type" = @AchievementType
                ON CONFLICT ("UserId", "AchievementId") DO UPDATE SET "CurrentValue" = EXCLUDED."CurrentValue"
                """,
                new { UserId = userId, Streak = streakValue, AchievementType = AchievementTypeStreakDays },
                transaction: tx,
                cancellationToken: cancellationToken));

    private static TimeZoneInfo ResolveTimeZone(string? streakTimeZoneId)
    {
        if (string.IsNullOrWhiteSpace(streakTimeZoneId))
            return TimeZoneInfo.Utc;

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(streakTimeZoneId.Trim());
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.Utc;
        }
    }

    private sealed record UserStreakRow(int Id, int Streak, string? StreakTimeZoneId, DateOnly LastStreakLocalActivityDate);
}
