using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.StudyReminders;

internal sealed class StudyRemindersJobHandler(StudyRemindersSettings settings, ILogger<StudyRemindersJobHandler> logger)
{
    private const int ReminderType = 0;
    private const int PushBatchSize = 500;
    private readonly FirebasePushSender _pushSender = new(settings.FirebaseServiceAccountJson, settings.FirebaseAppName);

    public async Task RunAsync(NpgsqlConnection connection, DateTime utcNow, CancellationToken cancellationToken)
    {
        logger.LogInformation("Study reminders job started");

        var disabledUserIds = (await connection.QueryAsync<int>(
            new CommandDefinition(
                DisableInactiveSystemReminderQuery,
                new
                {
                    RunUtc = utcNow,
                    settings.SystemDisableAfterInactiveDays
                },
                cancellationToken: cancellationToken)))
            .Distinct()
            .ToArray();

        if (disabledUserIds.Length > 0)
        {
            var disabledTokens = (await connection.QueryAsync<string>(
                    new CommandDefinition(
                        FetchTokensByUserIdsQuery,
                        new { UserIds = disabledUserIds },
                        cancellationToken: cancellationToken)))
                .Distinct()
                .ToList();

            var disabledInvalidTokens = await SendPushAndCollectInvalidTokensAsync(
                disabledTokens,
                tokens => _pushSender.SendReminderSystemDisabledAsync(tokens, settings.SystemDisableAfterInactiveDays, cancellationToken));

            await DeleteInvalidTokensAsync(connection, disabledInvalidTokens, cancellationToken);

            logger.LogInformation(
                "Study reminders job disabled system reminder gate for {DisabledCount} inactive users",
                disabledUserIds.Length);
        }

        var recipients = (await connection.QueryAsync<ReminderRecipient>(
                new CommandDefinition(DueRecipientsQuery, new
                {
                    RunUtc = utcNow,
                    settings.RecentSessionsCount,
                    settings.ReminderLeadMinutes
                }, cancellationToken: cancellationToken)))
            .Distinct()
            .ToArray();

        if (recipients.Length == 0)
        {
            logger.LogInformation("Study reminders job finished: no candidates");
            return;
        }

        var insertedRecipients = (await connection.QueryAsync<ReminderRecipient>(
                new CommandDefinition(
                    InsertDeliveriesQuery,
                    new
                    {
                        UserIds = recipients.Select(x => x.UserId).ToArray(),
                        LocalDates = recipients.Select(x => x.LocalDate).ToArray(),
                        ReminderType,
                        DeliveredAt = utcNow
                    },
                    cancellationToken: cancellationToken)))
            .ToHashSet();

        if (insertedRecipients.Count == 0)
        {
            logger.LogInformation("Study reminders job finished: all candidate reminders were already delivered");
            return;
        }

        var tokensToNotify = (await connection.QueryAsync<string>(
                new CommandDefinition(
                    FetchTokensQuery,
                    new
                    {
                        UserIds = insertedRecipients.Select(x => x.UserId).ToArray(),
                        LocalDates = insertedRecipients.Select(x => x.LocalDate).ToArray(),
                        ReminderType
                    },
                    cancellationToken: cancellationToken)))
            .Distinct()
            .ToList();

        if (tokensToNotify.Count == 0)
        {
            logger.LogInformation(
                "Study reminders job finished: inserted {DeliveredCount} reminders but no device tokens found",
                insertedRecipients.Count);
            return;
        }

        var invalidTokens = await SendPushAndCollectInvalidTokensAsync(
            tokensToNotify,
            tokens => _pushSender.SendStudyReminderAsync(tokens, cancellationToken));
        await DeleteInvalidTokensAsync(connection, invalidTokens, cancellationToken);

        logger.LogInformation(
            "Study reminders job finished: delivered reminders for {DeliveredCount} users and notified {TokenCount} tokens",
            insertedRecipients.Count,
            tokensToNotify.Count);
    }

    private static readonly string DueRecipientsQuery =
        $"""
        WITH eligible_users AS (
            SELECT
                u."Id" AS "UserId",
                COALESCE(NULLIF(BTRIM(u."StreakTimeZoneId"), ''), 'UTC') AS "TimeZoneId"
            FROM "eduriam"."AspNetUsers" u
            INNER JOIN "eduriam"."Preferences" p ON p."UserId" = u."Id"
            INNER JOIN "eduriam"."NotificationPreferences" np ON np."PreferenceId" = p."Id"
            WHERE np."SmartStudyReminderEnabled" = TRUE
              AND np."SmartStudyReminderSystemEnabled" = TRUE
        ),
        recent_sessions AS (
            SELECT
                s."UserId",
                s."StartedAt",
                ROW_NUMBER() OVER (PARTITION BY s."UserId" ORDER BY s."StartedAt" DESC) AS "Rn"
            FROM "eduriam"."StudySessionStatistics" s
            INNER JOIN eligible_users eu ON eu."UserId" = s."UserId"
        ),
        limited_sessions AS (
            SELECT rs."UserId", rs."StartedAt"
            FROM recent_sessions rs
            WHERE rs."Rn" <= @RecentSessionsCount
        ),
        session_buckets AS (
            SELECT
                eu."UserId",
                eu."TimeZoneId",
                (
                    (
                        EXTRACT(HOUR FROM timezone(eu."TimeZoneId", ls."StartedAt"))::int * 60
                        + EXTRACT(MINUTE FROM timezone(eu."TimeZoneId", ls."StartedAt"))::int
                    ) / 15
                ) * 15 AS "BucketMinute"
            FROM eligible_users eu
            INNER JOIN limited_sessions ls ON ls."UserId" = eu."UserId"
        ),
        expected_buckets AS (
            SELECT
                sb."UserId",
                sb."TimeZoneId",
                sb."BucketMinute",
                ROW_NUMBER() OVER (
                    PARTITION BY sb."UserId"
                    ORDER BY COUNT(*) DESC, sb."BucketMinute" ASC
                ) AS "BucketRank"
            FROM session_buckets sb
            GROUP BY sb."UserId", sb."TimeZoneId", sb."BucketMinute"
        ),
        targets AS (
            SELECT
                eb."UserId",
                eb."TimeZoneId",
                timezone(eb."TimeZoneId", @RunUtc)::date AS "LocalDate",
                (
                    date_trunc('day', timezone(eb."TimeZoneId", @RunUtc))
                    + make_interval(mins => ((eb."BucketMinute" - @ReminderLeadMinutes + 1440) % 1440))
                ) AS "ReminderLocalTimestamp"
            FROM expected_buckets eb
            WHERE eb."BucketRank" = 1
        ),
        due_targets AS (
            SELECT
                t."UserId",
                t."TimeZoneId",
                t."LocalDate"
            FROM targets t
            WHERE t."ReminderLocalTimestamp" <= timezone(t."TimeZoneId", @RunUtc)
        ),
        not_studied_today AS (
            SELECT dt."UserId", dt."LocalDate"
            FROM due_targets dt
            WHERE NOT EXISTS (
                SELECT 1
                FROM "eduriam"."StudySessionStatistics" s
                WHERE s."UserId" = dt."UserId"
                  AND timezone(dt."TimeZoneId", s."StartedAt")::date = dt."LocalDate"
            )
        ),
        undelivered AS (
            SELECT nst."UserId", nst."LocalDate"
            FROM not_studied_today nst
            WHERE NOT EXISTS (
                SELECT 1
                FROM "eduriam"."StudyReminderDeliveries" d
                WHERE d."UserId" = nst."UserId"
                  AND d."LocalDate" = nst."LocalDate"
                  AND d."ReminderType" = {ReminderType}
            )
        )
        SELECT ud."UserId", ud."LocalDate"
        FROM undelivered ud;
        """;

    private const string DisableInactiveSystemReminderQuery =
        """
        WITH last_sessions AS (
            SELECT s."UserId", MAX(s."StartedAt") AS "LastStartedAt"
            FROM "eduriam"."StudySessionStatistics" s
            GROUP BY s."UserId"
        )
        UPDATE "eduriam"."NotificationPreferences" np
        SET "SmartStudyReminderSystemEnabled" = FALSE
        FROM "eduriam"."Preferences" p
        LEFT JOIN last_sessions ls ON ls."UserId" = p."UserId"
        WHERE np."PreferenceId" = p."Id"
          AND np."SmartStudyReminderEnabled" = TRUE
          AND np."SmartStudyReminderSystemEnabled" = TRUE
          AND (
              ls."LastStartedAt" IS NULL
              OR ls."LastStartedAt" < @RunUtc - (@SystemDisableAfterInactiveDays * INTERVAL '1 day')
          )
        RETURNING p."UserId";
        """;

    // Idempotency contract: the unique key ("UserId","LocalDate","ReminderType") deduplicates retries/parallel runs.
    private const string InsertDeliveriesQuery =
        """
        INSERT INTO "eduriam"."StudyReminderDeliveries" ("UserId", "LocalDate", "ReminderType", "DeliveredAt")
        SELECT src."UserId", src."LocalDate", @ReminderType, @DeliveredAt
        FROM UNNEST(@UserIds::integer[], @LocalDates::date[]) AS src("UserId", "LocalDate")
        ON CONFLICT ("UserId", "LocalDate", "ReminderType") DO NOTHING
        RETURNING "UserId", "LocalDate";
        """;

    private const string FetchTokensQuery =
        """
        SELECT DISTINCT dt."Token"
        FROM UNNEST(@UserIds::integer[], @LocalDates::date[]) AS src("UserId", "LocalDate")
        INNER JOIN "eduriam"."StudyReminderDeliveries" d ON d."UserId" = src."UserId"
            AND d."LocalDate" = src."LocalDate"
            AND d."ReminderType" = @ReminderType
        INNER JOIN "eduriam"."UserDeviceTokens" dt ON dt."UserId" = src."UserId";
        """;

    private const string FetchTokensByUserIdsQuery =
        """
        SELECT DISTINCT dt."Token"
        FROM "eduriam"."UserDeviceTokens" dt
        WHERE dt."UserId" = ANY(@UserIds);
        """;

    private readonly record struct ReminderRecipient(int UserId, DateOnly LocalDate);

    private async Task<HashSet<string>> SendPushAndCollectInvalidTokensAsync(
        IReadOnlyList<string> tokens,
        Func<IReadOnlyList<string>, Task<IReadOnlySet<string>>> sendBatchAsync)
    {
        var invalidTokens = new HashSet<string>();
        foreach (var batch in Batch(tokens.ToList(), PushBatchSize))
        {
            var batchInvalidTokens = await sendBatchAsync(batch);
            invalidTokens.UnionWith(batchInvalidTokens);
        }

        return invalidTokens;
    }

    private static async Task DeleteInvalidTokensAsync(
        NpgsqlConnection connection,
        IReadOnlySet<string> invalidTokens,
        CancellationToken cancellationToken)
    {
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

    private static IEnumerable<IReadOnlyList<string>> Batch(List<string> source, int size)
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
