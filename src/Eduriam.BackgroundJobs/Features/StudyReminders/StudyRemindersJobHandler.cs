using Dapper;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.StudyReminders;

internal sealed class StudyRemindersJobHandler(StudyRemindersSettings settings, ILogger<StudyRemindersJobHandler> logger)
{
    private const int ReminderType = 0;
    private const int PushBatchSize = 500;
    private readonly FirebasePushSender _pushSender = new(settings.FirebaseServiceAccountJson);

    public async Task RunAsync(NpgsqlConnection connection, DateTime utcNow, CancellationToken cancellationToken)
    {
        logger.LogInformation("Study reminders job started");
        var recipients = (await connection.QueryAsync<ReminderRecipient>(
                new CommandDefinition(DueRecipientsQuery, new
                {
                    RunUtc = utcNow,
                    settings.RecentSessionsCount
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

        var invalidTokens = new HashSet<string>();
        foreach (var batch in Batch(tokensToNotify, PushBatchSize))
        {
            var batchInvalidTokens = await _pushSender.SendStudyReminderAsync(batch, cancellationToken);
            invalidTokens.UnionWith(batchInvalidTokens);
        }

        if (invalidTokens.Count > 0)
        {
            await connection.ExecuteAsync(
                new CommandDefinition(
                    """
                    DELETE FROM "UserDeviceTokens"
                    WHERE "Token" = ANY(@Tokens);
                    """,
                    new { Tokens = invalidTokens.ToArray() },
                    cancellationToken: cancellationToken));
        }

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
                COALESCE(NULLIF(BTRIM(u."StreakTimeZoneId"), ''), 'UTC') AS "TimeZoneId",
                np."StudyReminderMinutesBefore" AS "ReminderMinutesBefore"
            FROM "AspNetUsers" u
            INNER JOIN "Preferences" p ON p."UserId" = u."Id"
            INNER JOIN "NotificationPreferences" np ON np."PreferenceId" = p."Id"
            WHERE np."StudyReminderMinutesBefore" IS NOT NULL
        ),
        recent_sessions AS (
            SELECT
                s."UserId",
                s."StartedAt",
                ROW_NUMBER() OVER (PARTITION BY s."UserId" ORDER BY s."StartedAt" DESC) AS "Rn"
            FROM "StudySessionStatistics" s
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
                eu."ReminderMinutesBefore",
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
                sb."ReminderMinutesBefore",
                sb."BucketMinute",
                ROW_NUMBER() OVER (
                    PARTITION BY sb."UserId"
                    ORDER BY COUNT(*) DESC, sb."BucketMinute" ASC
                ) AS "BucketRank"
            FROM session_buckets sb
            GROUP BY sb."UserId", sb."TimeZoneId", sb."ReminderMinutesBefore", sb."BucketMinute"
        ),
        targets AS (
            SELECT
                eb."UserId",
                eb."TimeZoneId",
                timezone(eb."TimeZoneId", @RunUtc)::date AS "LocalDate",
                (
                    date_trunc('day', timezone(eb."TimeZoneId", @RunUtc))
                    + make_interval(mins => ((eb."BucketMinute" - eb."ReminderMinutesBefore" + 1440) % 1440))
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
                FROM "StudySessionStatistics" s
                WHERE s."UserId" = dt."UserId"
                  AND timezone(dt."TimeZoneId", s."StartedAt")::date = dt."LocalDate"
            )
        ),
        undelivered AS (
            SELECT nst."UserId", nst."LocalDate"
            FROM not_studied_today nst
            WHERE NOT EXISTS (
                SELECT 1
                FROM "StudyReminderDeliveries" d
                WHERE d."UserId" = nst."UserId"
                  AND d."LocalDate" = nst."LocalDate"
                  AND d."ReminderType" = {ReminderType}
            )
        )
        SELECT ud."UserId", ud."LocalDate"
        FROM undelivered ud;
        """;

    private const string InsertDeliveriesQuery =
        """
        INSERT INTO "StudyReminderDeliveries" ("UserId", "LocalDate", "ReminderType", "DeliveredAt")
        SELECT src."UserId", src."LocalDate", @ReminderType, @DeliveredAt
        FROM UNNEST(@UserIds::integer[], @LocalDates::date[]) AS src("UserId", "LocalDate")
        ON CONFLICT ("UserId", "LocalDate", "ReminderType") DO NOTHING
        RETURNING "UserId", "LocalDate";
        """;

    private const string FetchTokensQuery =
        """
        SELECT DISTINCT dt."Token"
        FROM UNNEST(@UserIds::integer[], @LocalDates::date[]) AS src("UserId", "LocalDate")
        INNER JOIN "StudyReminderDeliveries" d ON d."UserId" = src."UserId"
            AND d."LocalDate" = src."LocalDate"
            AND d."ReminderType" = @ReminderType
        INNER JOIN "UserDeviceTokens" dt ON dt."UserId" = src."UserId";
        """;

    private readonly record struct ReminderRecipient(int UserId, DateOnly LocalDate);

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
