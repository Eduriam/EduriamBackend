using System.Text.Json;
using Eduriam.BackgroundJobs.Features.Leagues;
using Microsoft.Extensions.Configuration;

namespace Eduriam.BackgroundJobs.Common;

internal sealed class BackgroundJobsConfiguration
{
    public TournamentScheduleSettings TournamentSchedule { get; init; } = default!;
    public TournamentSlotSettings TournamentSlots { get; init; } = new();
    public string ApiSecret { get; init; } = default!;

    public static BackgroundJobsConfiguration Load()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false);

        var secretsFromJson = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        ApplyAppSecretsJson(secretsFromJson);
        if (secretsFromJson.Count > 0)
            builder.AddInMemoryCollection(secretsFromJson);

        var configuration = builder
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
            ApiSecret = GetApiSecret(configuration),
        };
    }

    private static void ApplyAppSecretsJson(Dictionary<string, string?> secrets)
    {
        var appSecretsJson = Environment.GetEnvironmentVariable("AppSecretsJson");
        if (string.IsNullOrEmpty(appSecretsJson))
            return;

        var settings = JsonSerializer.Deserialize<AppSecretsSettings>(appSecretsJson);
        if (settings?.BackgroundJobs is null || string.IsNullOrWhiteSpace(settings.BackgroundJobs.ApiSecret))
            return;

        secrets["BackgroundJobs:ApiSecret"] = settings.BackgroundJobs.ApiSecret;
    }

    private static string GetApiSecret(IConfiguration configuration)
    {
        var value = configuration["BackgroundJobs:ApiSecret"];
        if (!string.IsNullOrWhiteSpace(value))
            return value;

        throw new InvalidOperationException(
            "Missing job dispatcher secret: set AppSecretsJson with BackgroundJobs.ApiSecret, or BackgroundJobs:ApiSecret / BackgroundJobs__ApiSecret.");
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

    private sealed class AppSecretsSettings
    {
        public BackgroundJobsSecretsSettings? BackgroundJobs { get; set; }
    }

    private sealed class BackgroundJobsSecretsSettings
    {
        public string ApiSecret { get; set; } = default!;
    }
}
