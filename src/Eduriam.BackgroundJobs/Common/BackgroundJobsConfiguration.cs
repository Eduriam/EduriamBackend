using Eduriam.BackgroundJobs.Features.Leagues;
using Microsoft.Extensions.Configuration;

namespace Eduriam.BackgroundJobs.Common;

internal sealed class BackgroundJobsConfiguration
{
    public TournamentScheduleSettings TournamentSchedule { get; init; } = default!;
    public TournamentSlotSettings TournamentSlots { get; init; } = new();
    public InternalApiSettings InternalApi { get; init; } = new();

    public static BackgroundJobsConfiguration Load()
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
            },
            TournamentSlots = new TournamentSlotSettings
            {
                PromotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:PromotionSlots"),
                DemotionSlots = GetRequiredInt(configuration, "BackgroundJobs:TournamentSlots:DemotionSlots"),
            },
            InternalApi = new InternalApiSettings
            {
                BaseUrl = configuration["BackgroundJobs:InternalApi:BaseUrl"]!,
                ClientId = configuration["BackgroundJobs:InternalApi:ClientId"]!,
                ClientSecret = configuration["BackgroundJobs:InternalApi:ClientSecret"]!,
            },
        };
    }

    private static string GetRequiredString(IConfiguration configuration, string key)
        => configuration[key] ?? throw new InvalidOperationException($"Missing required configuration key '{key}'.");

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
