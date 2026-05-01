using Dapper;
using Eduriam.BackgroundJobs.Common;
using Eduriam.BackgroundJobs.Features.StudyReminders;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentJobHandler
{
    private readonly TournamentSlotSettings _tournamentSlotSettings;
    private readonly TimeZoneInfo _tournamentTimeZone;
    private readonly int _activeWeekDurationHours;
    private readonly int _leaderboardRiskNotificationOffsetHours;
    private readonly int _leaderboardRiskNotificationWindowHours;
    private readonly InternalApiSettings _internalApi;
    private readonly FirebasePushSender _pushSender;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<TournamentJobHandler> _logger;
    private const int PushBatchSize = 500;

    public TournamentJobHandler(TournamentSlotSettings tournamentSlotSettings, TimeZoneInfo tournamentTimeZone,
        int activeWeekDurationHours, int leaderboardRiskNotificationOffsetHours, int leaderboardRiskNotificationWindowHours,
        InternalApiSettings internalApi, FirebasePushSender pushSender,
        IHttpClientFactory httpClientFactory, ILogger<TournamentJobHandler> logger)
    {
        _tournamentSlotSettings = tournamentSlotSettings;
        _tournamentTimeZone = tournamentTimeZone;
        _activeWeekDurationHours = activeWeekDurationHours;
        _leaderboardRiskNotificationOffsetHours = leaderboardRiskNotificationOffsetHours;
        _leaderboardRiskNotificationWindowHours = leaderboardRiskNotificationWindowHours;
        _internalApi = internalApi;
        _pushSender = pushSender;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<TournamentSettlementPayload?> RunAsync(NpgsqlConnection connection, DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Tournament job started at {UtcNow:O}", utcNow);
        await SendDemotionRiskNotificationsAsync(connection, utcNow, cancellationToken);
        var settlement = await CloseTournamentAsync(connection, utcNow);
        await ProvisionTournamentAsync(connection, utcNow);
        if (settlement is not null && settlement.HasAny)
        {
            _logger.LogInformation(
                "Posting tournament settlement: {LeagueChanges} league changes, {FirstPlaces} first places",
                settlement.LeagueChanges.Count,
                settlement.FirstPlaces.Count);
            await TournamentSettlementHttp.PostAsync(_httpClientFactory, settlement, _internalApi, cancellationToken);
        }
        else
        {
            _logger.LogInformation("Tournament job finished with no settlement payload to post");
        }

        return settlement;
    }

    private async Task SendDemotionRiskNotificationsAsync(NpgsqlConnection connection, DateTime utcNow, CancellationToken cancellationToken)
    {
        var candidateUserIds = (await connection.QueryAsync<int>(
                new CommandDefinition(
                    """
                    WITH active_tournament AS (
                        SELECT t."Id", t."StartsAtUtc", t."StartsAtUtc" + make_interval(hours => @ActiveWeekDurationHours) AS "EndsAtUtc"
                        FROM "eduriam"."LeagueTournaments" t
                        WHERE t."EndsAtUtc" IS NULL
                          AND t."StartsAtUtc" <= @UtcNow
                          AND t."StartsAtUtc" + make_interval(hours => @ActiveWeekDurationHours) > @UtcNow
                        ORDER BY t."StartsAtUtc"
                        LIMIT 1
                    ),
                    in_window AS (
                        SELECT at."Id"
                        FROM active_tournament at
                        WHERE @UtcNow >= at."EndsAtUtc" - make_interval(hours => @OffsetHours)
                          AND @UtcNow < at."EndsAtUtc" - make_interval(hours => @OffsetHours) + make_interval(hours => @WindowHours)
                    ),
                    ranked AS (
                        SELECT
                            p."Id",
                            p."UserId",
                            ROW_NUMBER() OVER (PARTITION BY p."TournamentGroupId" ORDER BY p."Score" DESC, p."JoinedAtUtc" ASC, p."UserId" ASC) AS "Rank",
                            COUNT(*) OVER (PARTITION BY p."TournamentGroupId") AS "GroupCount",
                            u."CurrentLeague"
                        FROM "eduriam"."TournamentGroupUsers" p
                        INNER JOIN "eduriam"."TournamentGroups" g ON g."Id" = p."TournamentGroupId"
                        INNER JOIN in_window w ON w."Id" = g."LeagueTournamentId"
                        INNER JOIN "eduriam"."AspNetUsers" u ON u."Id" = p."UserId"
                        INNER JOIN "eduriam"."Preferences" pr ON pr."UserId" = p."UserId"
                        INNER JOIN "eduriam"."NotificationPreferences" np ON np."PreferenceId" = pr."Id"
                        WHERE np."LeaderboardStatus" = TRUE
                          AND u."CurrentLeague" > 0
                          AND p."DemotionRiskNotificationSentAt" IS NULL
                    )
                    UPDATE "eduriam"."TournamentGroupUsers" p
                    SET "DemotionRiskNotificationSentAt" = @UtcNow
                    FROM ranked r
                    WHERE p."Id" = r."Id"
                      AND r."Rank" > r."GroupCount" - (
                          CASE
                              WHEN r."CurrentLeague" = @BottomLeague THEN @BottomLeagueDemotionSlots
                              WHEN r."CurrentLeague" = @TopLeague THEN @TopLeagueDemotionSlots
                              ELSE @DefaultDemotionSlots
                          END
                      )
                    RETURNING p."UserId";
                    """,
                    new
                    {
                        UtcNow = utcNow,
                        ActiveWeekDurationHours = _activeWeekDurationHours,
                        OffsetHours = _leaderboardRiskNotificationOffsetHours,
                        WindowHours = _leaderboardRiskNotificationWindowHours,
                        BottomLeague = (int)LeagueType.Iron,
                        TopLeague = (int)LeagueType.Mythic,
                        _tournamentSlotSettings.BottomLeagueDemotionSlots,
                        _tournamentSlotSettings.TopLeagueDemotionSlots,
                        _tournamentSlotSettings.DefaultDemotionSlots
                    },
                    cancellationToken: cancellationToken)))
            .Distinct()
            .ToArray();

        if (candidateUserIds.Length == 0)
            return;

        var tokens = (await connection.QueryAsync<string>(
                new CommandDefinition(
                    """
                    SELECT DISTINCT dt."Token"
                    FROM "eduriam"."UserDeviceTokens" dt
                    WHERE dt."UserId" = ANY(@UserIds);
                    """,
                    new { UserIds = candidateUserIds },
                    cancellationToken: cancellationToken)))
            .Distinct()
            .ToList();

        if (tokens.Count == 0)
            return;

        var invalidTokens = new HashSet<string>();
        foreach (var batch in Batch(tokens, PushBatchSize))
        {
            var batchInvalidTokens = await _pushSender.SendLeaderboardDemotionRiskAsync(batch, cancellationToken);
            invalidTokens.UnionWith(batchInvalidTokens);
        }

        if (invalidTokens.Count == 0)
            return;

        await connection.ExecuteAsync(
            new CommandDefinition(
                """
                DELETE FROM "eduriam"."UserDeviceTokens"
                WHERE "Token" = ANY(@Tokens);
                """,
                new { Tokens = invalidTokens.ToArray() },
                cancellationToken: cancellationToken));
    }

    public async Task ProvisionTournamentAsync(NpgsqlConnection connection, DateTime utcNow)
    {
        var startsAtUtc = WeekClock.GetUpcomingMondayUtc(utcNow, _tournamentTimeZone);
        var sql = """
                  INSERT INTO "eduriam"."LeagueTournaments" ("StartsAtUtc")
                  SELECT @StartsAtUtc
                  WHERE NOT EXISTS (
                      SELECT 1
                      FROM "eduriam"."LeagueTournaments"
                      WHERE "StartsAtUtc" = @StartsAtUtc
                  );
                  """;

        await connection.ExecuteAsync(sql, new { StartsAtUtc = startsAtUtc });
    }

    public async Task<TournamentSettlementPayload?> CloseTournamentAsync(NpgsqlConnection connection, DateTime utcNow)
    {
        await using var transaction = await connection.BeginTransactionAsync();
        var tournamentId = await connection.QuerySingleOrDefaultAsync<int?>(
            """
            SELECT "Id"
            FROM "eduriam"."LeagueTournaments"
            WHERE "EndsAtUtc" IS NULL
              AND "StartsAtUtc" + make_interval(hours => @ActiveWeekDurationHours) <= @UtcNow
            ORDER BY "StartsAtUtc"
            LIMIT 1
            FOR UPDATE;
            """,
            new { UtcNow = utcNow, ActiveWeekDurationHours = _activeWeekDurationHours },
            transaction);

        if (!tournamentId.HasValue)
        {
            await transaction.CommitAsync();
            _logger.LogInformation("No league tournament due for close at {UtcNow:O}", utcNow);
            return null;
        }

        _logger.LogInformation("Closing league tournament {TournamentId}", tournamentId.Value);

        var groups = await connection.QueryAsync<int>(
            """
            SELECT "Id"
            FROM "eduriam"."TournamentGroups"
            WHERE "LeagueTournamentId" = @TournamentId;
            """,
            new { TournamentId = tournamentId.Value },
            transaction);

        var leagueChanges = new List<LeagueChangeItemDto>();
        var firstPlaces = new List<FirstPlaceItemDto>();

        foreach (var groupId in groups)
            await EvaluateGroupAsync(connection, transaction, groupId, leagueChanges, firstPlaces);

        await connection.ExecuteAsync(
            """
            UPDATE "eduriam"."LeagueTournaments"
            SET "EndsAtUtc" = @UtcNow
            WHERE "Id" = @TournamentId
              AND "EndsAtUtc" IS NULL;
            """,
            new { TournamentId = tournamentId.Value, UtcNow = utcNow },
            transaction);

        await transaction.CommitAsync();

        if (leagueChanges.Count == 0 && firstPlaces.Count == 0)
            return null;

        return new TournamentSettlementPayload
        {
            LeagueChanges = leagueChanges,
            FirstPlaces = firstPlaces,
        };
    }

    private async Task EvaluateGroupAsync(NpgsqlConnection connection, NpgsqlTransaction transaction, int groupId,
        List<LeagueChangeItemDto> leagueChanges, List<FirstPlaceItemDto> firstPlaces)
    {
        var participants = (await connection.QueryAsync<TournamentGroupUserRow>(
                """
                SELECT p."Id", p."UserId", p."Score", p."JoinedAtUtc", u."CurrentLeague"
                FROM "eduriam"."TournamentGroupUsers" p
                INNER JOIN "eduriam"."AspNetUsers" u ON u."Id" = p."UserId"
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

        for (var i = 0; i < participants.Count; i++)
        {
            var participant = participants[i];
            participantIds[i] = participant.Id;
            resultRanks[i] = i + 1;

            if (!participant.CurrentLeague.HasValue)
                continue;

            var targetLeague = participant.CurrentLeague.Value;
            var promotionSlots = _tournamentSlotSettings.GetPromotionSlots(targetLeague);
            var demotionSlots = _tournamentSlotSettings.GetDemotionSlots(targetLeague);
            var shouldPromote = i < promotionSlots;
            var shouldDemote = i >= participants.Count - demotionSlots && !shouldPromote;
            if (shouldPromote && targetLeague < LeagueType.Mythic)
                targetLeague += 1;
            else if (shouldDemote && targetLeague > LeagueType.Iron)
                targetLeague -= 1;
            else
                continue;

            leagueUserIds.Add(participant.UserId);
            targetLeagues.Add(targetLeague);
            leagueChanges.Add(new LeagueChangeItemDto
            {
                UserId = participant.UserId,
                TargetLeague = (int)targetLeague,
                Promoted = shouldPromote,
            });
        }

        if (participantIds.Length > 0)
            await connection.ExecuteAsync(
                """
                UPDATE "eduriam"."TournamentGroupUsers" p
                SET "ResultRank" = data."ResultRank"
                FROM UNNEST(@ParticipantIds::integer[], @ResultRanks::integer[]) AS data("ParticipantId", "ResultRank")
                WHERE p."Id" = data."ParticipantId";
                """,
                new { ParticipantIds = participantIds, ResultRanks = resultRanks },
                transaction);

        if (participants.Count > 0)
        {
            var top = participants[0];
            if (top.CurrentLeague.HasValue)
            {
                firstPlaces.Add(new FirstPlaceItemDto
                {
                    UserId = top.UserId,
                    LeagueDuringTournament = (int)top.CurrentLeague.Value,
                });
            }
        }

        if (leagueUserIds.Count == 0)
            return;

        await connection.ExecuteAsync(
            """
            UPDATE "eduriam"."AspNetUsers" u
            SET "CurrentLeague" = data."TargetLeague"
            FROM UNNEST(@UserIds::integer[], @TargetLeagues::integer[]) AS data("UserId", "TargetLeague")
            WHERE u."Id" = data."UserId";
            """,
            new { UserIds = leagueUserIds.ToArray(), TargetLeagues = targetLeagues.Select(x => (int)x).ToArray() },
            transaction);
    }

    private sealed record TournamentGroupUserRow(int Id, int UserId, int Score, DateTime JoinedAtUtc, LeagueType? CurrentLeague);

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
