using Eduriam.BackgroundJobs.Features.Leagues;
using Microsoft.Extensions.Configuration;

namespace Eduriam.BackgroundJobs.Common;

internal sealed class BackgroundJobsConfiguration
{
    public LeagueSchedulerJobs LeagueJobs { get; init; } = new();
    public LeagueSlotSettings LeagueSlots { get; init; } = new();

    public static BackgroundJobsConfiguration Load()
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .AddEnvironmentVariables()
            .Build();

        return new BackgroundJobsConfiguration
        {
            LeagueJobs = new LeagueSchedulerJobs
            {
                ProvisionJob = GetRequiredString(configuration, "BackgroundJobs:LeagueJobs:ProvisionJob"),
                CloseJob = GetRequiredString(configuration, "BackgroundJobs:LeagueJobs:CloseJob"),
            },
            LeagueSlots = new LeagueSlotSettings
            {
                PromotionSlots = GetRequiredInt(configuration, "BackgroundJobs:LeagueSlots:PromotionSlots"),
                DemotionSlots = GetRequiredInt(configuration, "BackgroundJobs:LeagueSlots:DemotionSlots"),
            },
        };
    }

    private static string GetRequiredString(IConfiguration configuration, string key)
        => configuration[key] ?? throw new InvalidOperationException($"Missing required configuration key '{key}'.");

    private static int GetRequiredInt(IConfiguration configuration, string key)
    {
        var value = configuration[key] ?? throw new InvalidOperationException($"Missing required configuration key '{key}'.");
        return int.TryParse(value, out var parsed)
            ? parsed
            : throw new InvalidOperationException($"Invalid integer value for configuration key '{key}'.");
    }
}
