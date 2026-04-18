using Dapper;
using Eduriam.BackgroundJobs.Common;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentJobHandler
{
    private readonly TournamentSlotSettings _tournamentSlotSettings;
    private readonly TimeZoneInfo _tournamentTimeZone;

    public TournamentJobHandler(TournamentSlotSettings tournamentSlotSettings, TimeZoneInfo tournamentTimeZone)
    {
        _tournamentSlotSettings = tournamentSlotSettings;
        _tournamentTimeZone = tournamentTimeZone;
    }

    public async Task RunTournamentsAsync(NpgsqlConnection connection, DateTime utcNow)
    {
        await CloseTournamentAsync(connection, utcNow);
        await ProvisionTournamentAsync(connection, utcNow);
    }

    public async Task ProvisionTournamentAsync(NpgsqlConnection connection, DateTime utcNow)
    {
        var startsAtUtc = WeekClock.GetUpcomingMondayUtc(utcNow, _tournamentTimeZone);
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

        var participantIds = new int[participants.Count];
        var resultRanks = new int[participants.Count];
        var leagueUserIds = new List<int>();
        var targetLeagues = new List<LeagueType>();
        var noticeUserIds = new List<int>();
        var noticeTypes = new List<string>();
        var noticeLeagues = new List<LeagueType>();

        for (var i = 0; i < participants.Count; i++)
        {
            var participant = participants[i];
            participantIds[i] = participant.Id;
            resultRanks[i] = i + 1;

            if (!participant.CurrentLeague.HasValue)
                continue;

            var targetLeague = participant.CurrentLeague.Value;
            var shouldPromote = i < _tournamentSlotSettings.PromotionSlots;
            var shouldDemote = i >= participants.Count - _tournamentSlotSettings.DemotionSlots && !shouldPromote;
            if (shouldPromote && targetLeague < LeagueType.Mythic)
                targetLeague += 1;
            else if (shouldDemote && targetLeague > LeagueType.Iron)
                targetLeague -= 1;
            else
                continue;

            leagueUserIds.Add(participant.UserId);
            targetLeagues.Add(targetLeague);
            noticeUserIds.Add(participant.UserId);
            noticeTypes.Add(shouldPromote ? "LEAGUE_PROMOTED" : "LEAGUE_DEMOTED");
            noticeLeagues.Add(targetLeague);
        }

        if (participantIds.Length > 0)
            await connection.ExecuteAsync(
                """
                UPDATE "TournamentGroupUsers" p
                SET "ResultRank" = data."ResultRank"
                FROM UNNEST(@ParticipantIds::integer[], @ResultRanks::integer[]) AS data("ParticipantId", "ResultRank")
                WHERE p."Id" = data."ParticipantId";
                """,
                new { ParticipantIds = participantIds, ResultRanks = resultRanks },
                transaction);

        if (leagueUserIds.Count == 0)
            return;

        await connection.ExecuteAsync(
            """
            UPDATE "AspNetUsers" u
            SET "CurrentLeague" = data."TargetLeague"
            FROM UNNEST(@UserIds::integer[], @TargetLeagues::integer[]) AS data("UserId", "TargetLeague")
            WHERE u."Id" = data."UserId";
            """,
            new { UserIds = leagueUserIds.ToArray(), TargetLeagues = targetLeagues.Select(x => (int)x).ToArray() },
            transaction);

        await connection.ExecuteAsync(
            """
            INSERT INTO "UserNotices" ("UserId", "Type", "PayloadJson", "CreatedAt")
            SELECT data."UserId", data."Type", jsonb_build_object('league', data."TargetLeague"), @CreatedAt
            FROM UNNEST(@UserIds::integer[], @Types::text[], @TargetLeagues::integer[]) AS data("UserId", "Type", "TargetLeague");
            """,
            new
            {
                UserIds = noticeUserIds.ToArray(),
                Types = noticeTypes.ToArray(),
                TargetLeagues = noticeLeagues.Select(x => (int)x).ToArray(),
                CreatedAt = utcNow
            },
            transaction);
    }

    private sealed record TournamentGroupUserRow(int Id, int UserId, int Score, DateTime JoinedAtUtc, LeagueType? CurrentLeague);
}
