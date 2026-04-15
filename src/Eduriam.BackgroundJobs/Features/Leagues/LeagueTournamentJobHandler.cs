using System.Text.Json;
using Dapper;
using Eduriam.BackgroundJobs.Common;
using Eduriam.Data.Enums;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class LeagueTournamentJobHandler
{
    private readonly LeagueSlotSettings _leagueSlotSettings;

    public LeagueTournamentJobHandler(LeagueSlotSettings leagueSlotSettings)
    {
        _leagueSlotSettings = leagueSlotSettings;
    }

    public async Task ProvisionTournamentAsync(NpgsqlConnection connection, DateTime utcNow)
    {
        var startsAtUtc = WeekClock.GetUpcomingMondayUtc(utcNow);
        var sql = """
                  INSERT INTO "LeagueTournaments" ("StartsAtUtc")
                  SELECT @StartsAtUtc
                  WHERE NOT EXISTS (
                      SELECT 1
                      FROM "LeagueTournaments"
                      WHERE "StartsAtUtc" = @StartsAtUtc
                  );
                  """;

        await connection.ExecuteAsync(sql, new { StartsAtUtc = startsAtUtc });
    }

    public async Task CloseTournamentAsync(NpgsqlConnection connection, DateTime utcNow)
    {
        await using var transaction = await connection.BeginTransactionAsync();
        var tournamentId = await connection.QuerySingleOrDefaultAsync<int?>(
            """
            SELECT "Id"
            FROM "LeagueTournaments"
            WHERE "EndsAtUtc" IS NULL
              AND "StartsAtUtc" + INTERVAL '6 days 20 hours' <= @UtcNow
            ORDER BY "StartsAtUtc"
            LIMIT 1
            FOR UPDATE;
            """,
            new { UtcNow = utcNow },
            transaction);

        if (!tournamentId.HasValue)
        {
            await transaction.CommitAsync();
            return;
        }

        var groups = await connection.QueryAsync<int>(
            """
            SELECT "Id"
            FROM "TournamentGroups"
            WHERE "LeagueTournamentId" = @TournamentId;
            """,
            new { TournamentId = tournamentId.Value },
            transaction);

        foreach (var groupId in groups)
            await EvaluateGroupAsync(connection, transaction, groupId, utcNow);

        await connection.ExecuteAsync(
            """
            UPDATE "LeagueTournaments"
            SET "EndsAtUtc" = @UtcNow
            WHERE "Id" = @TournamentId
              AND "EndsAtUtc" IS NULL;
            """,
            new { TournamentId = tournamentId.Value, UtcNow = utcNow },
            transaction);

        await transaction.CommitAsync();
    }

    private async Task EvaluateGroupAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, int groupId,
        DateTime utcNow)
    {
        var participants = (await connection.QueryAsync<TournamentGroupUserRow>(
                """
                SELECT p."Id", p."UserId", p."Score", p."JoinedAtUtc", u."CurrentLeague"
                FROM "TournamentGroupUsers" p
                INNER JOIN "AspNetUsers" u ON u."Id" = p."UserId"
                WHERE p."TournamentGroupId" = @GroupId
                ORDER BY p."Score" DESC, p."JoinedAtUtc" ASC, p."UserId" ASC;
                """,
                new { GroupId = groupId },
                transaction))
            .ToList();

        for (var i = 0; i < participants.Count; i++)
        {
            var participant = participants[i];
            await connection.ExecuteAsync(
                """UPDATE "TournamentGroupUsers" SET "ResultRank" = @ResultRank WHERE "Id" = @ParticipantId;""",
                new { ResultRank = i + 1, ParticipantId = participant.Id },
                transaction);

            if (!participant.CurrentLeague.HasValue)
                continue;

            var targetLeague = participant.CurrentLeague.Value;
            var shouldPromote = i < _leagueSlotSettings.PromotionSlots;
            var shouldDemote = i >= participants.Count - _leagueSlotSettings.DemotionSlots && !shouldPromote;
            if (shouldPromote && targetLeague < LeagueType.Mythic)
                targetLeague += 1;
            else if (shouldDemote && targetLeague > LeagueType.Iron)
                targetLeague -= 1;
            else
                continue;

            await connection.ExecuteAsync(
                """UPDATE "AspNetUsers" SET "CurrentLeague" = @TargetLeague WHERE "Id" = @UserId;""",
                new { TargetLeague = targetLeague, participant.UserId },
                transaction);

            var noticeType = shouldPromote ? "LEAGUE_PROMOTED" : "LEAGUE_DEMOTED";
            var payloadJson = JsonSerializer.Serialize(new { league = targetLeague });
            await connection.ExecuteAsync(
                """
                INSERT INTO "UserNotices" ("UserId", "Type", "PayloadJson", "CreatedAt")
                VALUES (@UserId, @Type, CAST(@PayloadJson AS jsonb), @CreatedAt);
                """,
                new { participant.UserId, Type = noticeType, PayloadJson = payloadJson, CreatedAt = utcNow },
                transaction);
        }
    }

    private sealed record TournamentGroupUserRow(int Id, int UserId, int Score, DateTime JoinedAtUtc, LeagueType? CurrentLeague);
}
