using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Streak;

internal sealed class StreaksJobHandler(ILogger<StreaksJobHandler> logger)
{
    private const int ShopItemTypeStreakFreeze = 0;
    private const int AchievementTypeStreakDays = 3;
    private const int NoticeTypeStreakLost = 1;
    private const int NoticeTypeStreakSaved = 2;
    private const int PushBatchSize = 500;
    private readonly StudyReminders.FirebasePushSender? _pushSender = null;

    public StreaksJobHandler(ILogger<StreaksJobHandler> logger, StudyReminders.FirebasePushSender? pushSender = null) : this(logger)
    {
        _pushSender = pushSender;
    }

    public async Task RunAsync(NpgsqlConnection connection, CancellationToken cancellationToken)
    {
        logger.LogInformation("Streak job started");
        await using var tx = await connection.BeginTransactionAsync(cancellationToken);
        var utcNow = DateTime.UtcNow;

        await connection.ExecuteAsync(
            new CommandDefinition(
                """DROP TABLE IF EXISTS streak_job_targets""",
                transaction: tx,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                $"""
                CREATE TEMP TABLE streak_job_targets AS
                SELECT
                    u."Id" AS "UserId",
                    u."Streak" AS "StreakSnapshot",
                    u."LastStreakLocalActivityDate" AS "LastLocal",
                    COALESCE(f."FreezeCount", 0) AS "FreezeCount",
                    ((timezone(COALESCE(NULLIF(BTRIM(u."StreakTimeZoneId"), ''), 'UTC'), now()))::date - 1) AS "LocalYesterday",
                    (((timezone(COALESCE(NULLIF(BTRIM(u."StreakTimeZoneId"), ''), 'UTC'), now()))::date - 1)
                        - u."LastStreakLocalActivityDate")::int AS "NeededDays",
                    LEAST(
                        (((timezone(COALESCE(NULLIF(BTRIM(u."StreakTimeZoneId"), ''), 'UTC'), now()))::date - 1)
                            - u."LastStreakLocalActivityDate")::int,
                        COALESCE(f."FreezeCount", 0)
                    ) AS "ConsumeDays"
                FROM "eduriam"."AspNetUsers" u
                LEFT JOIN (
                    SELECT usi."UserId", COUNT(*)::int AS "FreezeCount"
                    FROM "eduriam"."UserShopItems" usi
                    INNER JOIN "eduriam"."ShopItems" si ON si."Id" = usi."ShopItemId"
                    WHERE usi."ConsumedAt" IS NULL AND si."Type" = {ShopItemTypeStreakFreeze}
                    GROUP BY usi."UserId"
                ) f ON f."UserId" = u."Id"
                WHERE u."Streak" > 0
                  AND u."LastStreakLocalActivityDate" IS NOT NULL
                  AND u."LastStreakLocalActivityDate" < (
                      (timezone(COALESCE(NULLIF(BTRIM(u."StreakTimeZoneId"), ''), 'UTC'), now()))::date - 1
                  )
                """,
                transaction: tx,
                cancellationToken: cancellationToken));

        var touched = await connection.ExecuteScalarAsync<int>(
            new CommandDefinition(
                """SELECT COUNT(*)::int FROM streak_job_targets""",
                transaction: tx,
                cancellationToken: cancellationToken));

        if (touched == 0)
        {
            logger.LogInformation("Streak job finished: no users to process");
            await tx.CommitAsync(cancellationToken);
            return;
        }

        logger.LogInformation("Streak job processing {UserCount} users with missed local days", touched);

        await connection.ExecuteAsync(
            new CommandDefinition(
                $"""
                WITH ranked AS (
                    SELECT
                        usi."Id",
                        usi."UserId",
                        ROW_NUMBER() OVER (PARTITION BY usi."UserId" ORDER BY usi."Id") AS rn
                    FROM "eduriam"."UserShopItems" usi
                    INNER JOIN "eduriam"."ShopItems" si ON si."Id" = usi."ShopItemId"
                    INNER JOIN streak_job_targets t ON t."UserId" = usi."UserId"
                    WHERE usi."ConsumedAt" IS NULL
                      AND si."Type" = {ShopItemTypeStreakFreeze}
                      AND t."ConsumeDays" > 0
                )
                UPDATE "eduriam"."UserShopItems" usi
                SET "ConsumedAt" = @UtcNow
                FROM ranked r
                INNER JOIN streak_job_targets t ON t."UserId" = r."UserId" AND r.rn <= t."ConsumeDays"
                WHERE usi."Id" = r."Id"
                """,
                new { UtcNow = utcNow },
                transaction: tx,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE "eduriam"."AspNetUsers" u
                SET "Streak" = 0,
                    "LastStreakLocalActivityDate" = NULL
                FROM streak_job_targets t
                WHERE u."Id" = t."UserId"
                  AND t."FreezeCount" < t."NeededDays"
                """,
                transaction: tx,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                UPDATE "eduriam"."AspNetUsers" u
                SET "LastStreakLocalActivityDate" = u."LastStreakLocalActivityDate" + t."ConsumeDays"
                FROM streak_job_targets t
                WHERE u."Id" = t."UserId"
                  AND t."FreezeCount" >= t."NeededDays"
                """,
                transaction: tx,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                $"""
                INSERT INTO "eduriam"."UserNotices" ("UserId", "Type", "PayloadJson", "CreatedAt", "ActiveFrom")
                SELECT
                    t."UserId",
                    {NoticeTypeStreakSaved},
                    jsonb_build_object(
                        'streakDays', t."StreakSnapshot",
                        'freezesLeft', t."FreezeCount" - gs.n
                    ),
                    @UtcNow,
                    @UtcNow
                FROM streak_job_targets t
                CROSS JOIN LATERAL generate_series(1, t."ConsumeDays") AS gs(n)
                """,
                new { UtcNow = utcNow },
                transaction: tx,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                $"""
                INSERT INTO "eduriam"."UserNotices" ("UserId", "Type", "PayloadJson", "CreatedAt", "ActiveFrom")
                SELECT
                    t."UserId",
                    {NoticeTypeStreakLost},
                    jsonb_build_object('previousStreakDays', t."StreakSnapshot"),
                    @UtcNow,
                    @UtcNow
                FROM streak_job_targets t
                WHERE t."FreezeCount" < t."NeededDays"
                """,
                new { UtcNow = utcNow },
                transaction: tx,
                cancellationToken: cancellationToken));

        await connection.ExecuteAsync(
            new CommandDefinition(
                $"""
                INSERT INTO "eduriam"."UserAchievements" ("UserId", "AchievementId", "CurrentValue")
                SELECT t."UserId", a."Id", 0
                FROM streak_job_targets t
                CROSS JOIN "eduriam"."Achievements" a
                WHERE t."FreezeCount" < t."NeededDays"
                  AND a."Type" = {AchievementTypeStreakDays}
                ON CONFLICT ("UserId", "AchievementId") DO UPDATE SET "CurrentValue" = EXCLUDED."CurrentValue"
                """,
                transaction: tx,
                cancellationToken: cancellationToken));

        var usersToNotify = (await connection.QueryAsync<int>(
                new CommandDefinition(
                    """
                    SELECT t."UserId"
                    FROM streak_job_targets t
                    INNER JOIN "eduriam"."Preferences" p ON p."UserId" = t."UserId"
                    INNER JOIN "eduriam"."NotificationPreferences" np ON np."PreferenceId" = p."Id"
                    WHERE t."ConsumeDays" > 0
                      AND np."StreakFreezeUsed" = TRUE;
                    """,
                    transaction: tx,
                    cancellationToken: cancellationToken)))
            .Distinct()
            .ToArray();

        await tx.CommitAsync(cancellationToken);
        logger.LogInformation("Streak job committed for {UserCount} users", touched);

        if (_pushSender is null || usersToNotify.Length == 0)
            return;

        var tokens = (await connection.QueryAsync<string>(
                new CommandDefinition(
                    """
                    SELECT DISTINCT dt."Token"
                    FROM "eduriam"."UserDeviceTokens" dt
                    WHERE dt."UserId" = ANY(@UserIds);
                    """,
                    new { UserIds = usersToNotify },
                    cancellationToken: cancellationToken)))
            .Distinct()
            .ToList();

        if (tokens.Count == 0)
            return;

        foreach (var batch in Batch(tokens, PushBatchSize))
            await _pushSender.SendStreakFreezeUsedAsync(batch, cancellationToken);
    }

    private static IEnumerable<IReadOnlyList<string>> Batch(IReadOnlyList<string> source, int size)
    {
        for (var i = 0; i < source.Count; i += size)
        {
            var count = Math.Min(size, source.Count - i);
            var batch = new List<string>(count);
            for (var j = 0; j < count; j++)
                batch.Add(source[i + j]);
            yield return batch;
        }
    }
}
