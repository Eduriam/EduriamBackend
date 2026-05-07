using Eduriam.BackgroundJobs.Features.Leagues;
using Eduriam.BackgroundJobs.Features.StudyReminders;
using Microsoft.Extensions.Configuration;

namespace Eduriam.BackgroundJobs.Common;

internal sealed class BackgroundJobsConfiguration
{
    public TournamentScheduleSettings TournamentSchedule { get; init; } = default!;
    public TournamentSlotSettings TournamentSlots { get; init; } = new();
    public InternalApiSettings InternalApi { get; init; } = new();
    public StudyRemindersSettings StudyReminders { get; init; } = new();

    public static BackgroundJobsConfiguration Load(AppSecrets appSecrets)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        var tournamentTimeZoneId = GetRequiredString(configuration, "BackgroundJobs:TournamentSchedule:TimeZoneId");

        return new BackgroundJobsConfiguration
        {
            TournamentSchedule = new TournamentScheduleSettings
            {
                TimeZoneId = tournamentTimeZoneId,
                TimeZone = ResolveTimeZone(tournamentTimeZoneId),
                ActiveWeekDurationHours = GetRequiredInt(configuration, "BackgroundJobs:TournamentSchedule:ActiveWeekDurationHours"),
                LeaderboardRiskNotificationOffsetHours = GetRequiredInt(configuration, "BackgroundJobs:TournamentSchedule:LeaderboardRiskNotificationOffsetHours"),
                LeaderboardRiskNotificationWindowHours = GetRequiredInt(configuration, "BackgroundJobs:TournamentSchedule:LeaderboardRiskNotificationWindowHours"),
            },
            TournamentSlots = new TournamentSlotSettings
            {
                DefaultPromotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:DefaultPromotionSlots"),
                DefaultDemotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:DefaultDemotionSlots"),
                BottomLeaguePromotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:BottomLeaguePromotionSlots"),
                BottomLeagueDemotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:BottomLeagueDemotionSlots"),
                TopLeaguePromotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:TopLeaguePromotionSlots"),
                TopLeagueDemotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:TopLeagueDemotionSlots"),
            },
            InternalApi = new InternalApiSettings
            {
                BaseUrl = GetRequiredString(configuration, "BackgroundJobs:InternalApi:BaseUrl"),
                ClientId = GetRequiredString(appSecrets.InternalApi.ClientId, "AppSecretsJson.InternalApi.ClientId"),
                ClientSecret = GetRequiredString(appSecrets.InternalApi.ClientSecret, "AppSecretsJson.InternalApi.ClientSecret"),
            },
            StudyReminders = new StudyRemindersSettings
            {
                RecentSessionsCount = GetRequiredInt(configuration, "BackgroundJobs:StudyReminders:RecentSessionsCount"),
                ReminderLeadMinutes = GetRequiredInt(configuration, "BackgroundJobs:StudyReminders:ReminderLeadMinutes"),
                SystemDisableAfterInactiveDays = GetRequiredInt(configuration, "BackgroundJobs:StudyReminders:SystemDisableAfterInactiveDays"),
                FirebaseAppName = GetRequiredString(configuration, "BackgroundJobs:StudyReminders:FirebaseAppName"),
                FirebaseServiceAccountJson = appSecrets.FirebaseServiceAccountJson,
            },
        };
    }

    private static string GetRequiredString(IConfiguration configuration, string key)
        => configuration[key] ?? throw new InvalidOperationException($"Missing required configuration key '{key}'.");

    private static string GetRequiredString(string value, string key)
        => !string.IsNullOrWhiteSpace(value)
            ? value
            : throw new InvalidOperationException($"Missing required configuration key '{key}'.");

    private static TimeZoneInfo ResolveTimeZone(string timeZoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch (Exception exception)
        {
            throw new InvalidOperationException(
                $"Invalid BackgroundJobs:TournamentSchedule:TimeZoneId value '{timeZoneId}'. Use an IANA time zone id (e.g. Europe/Prague).",
                exception);
        }
    }

    private static int GetRequiredInt(IConfiguration configuration, string key)
    {
        var value = configuration[key] ?? throw new InvalidOperationException($"Missing required configuration key '{key}'.");
        return int.TryParse(value, out var parsed)
            ? parsed
            : throw new InvalidOperationException($"Invalid integer value for configuration key '{key}'.");
    }

}
