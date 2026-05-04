using System.Text.Json;
using Eduriam.Notifications.Push;
using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Eduriam.Application.Services.Implementations;

public sealed class PushNotificationService(AppDbContext dbContext, IConfiguration configuration, ILogger<PushNotificationService> logger) : IPushNotificationService
{
    private const string AppSecretsJsonEnvironmentVariable = "AppSecretsJson";
    private const string FirebaseAppNameConfigurationKey = "BackgroundJobs:StudyReminders:FirebaseAppName";
    private const string DefaultFirebaseAppName = "eduriam-app-notifications";

    private readonly Lazy<FirebasePushSender?> _sender = new(() => CreateSender(configuration, logger));

    public async Task SendNewFollowerNotificationAsync(int followedUserId, string followerName, CancellationToken cancellationToken = default)
    {
        var sender = _sender.Value;
        if (sender is null)
            return;

        var tokens = await dbContext.UserDeviceTokens
            .Where(x => x.UserId == followedUserId)
            .Select(x => x.Token)
            .Distinct()
            .ToListAsync(cancellationToken);

        if (tokens.Count == 0)
            return;

        var invalidTokens = await sender.SendAsync(tokens, PushMessages.NewFollower(followerName), cancellationToken);
        if (invalidTokens.Count == 0)
            return;

        await dbContext.UserDeviceTokens
            .Where(x => invalidTokens.Contains(x.Token))
            .ExecuteDeleteAsync(cancellationToken);
    }

    private static FirebasePushSender? CreateSender(IConfiguration configuration, ILogger logger)
    {
        var appSecretsJson = Environment.GetEnvironmentVariable(AppSecretsJsonEnvironmentVariable);
        if (string.IsNullOrWhiteSpace(appSecretsJson))
        {
            logger.LogWarning("{EnvironmentVariable} is not configured. Push notifications are disabled.", AppSecretsJsonEnvironmentVariable);
            return null;
        }

        try
        {
            var secrets = JsonSerializer.Deserialize<AppSecretsPayload>(appSecretsJson);
            if (secrets is null || string.IsNullOrWhiteSpace(secrets.FirebaseServiceAccountJson))
            {
                logger.LogWarning("FirebaseServiceAccountJson is missing in AppSecretsJson. Push notifications are disabled.");
                return null;
            }

            var appName = configuration[FirebaseAppNameConfigurationKey];
            if (string.IsNullOrWhiteSpace(appName))
                appName = DefaultFirebaseAppName;

            return new FirebasePushSender(secrets.FirebaseServiceAccountJson, appName);
        }
        catch (JsonException exception)
        {
            logger.LogWarning(exception, "Invalid AppSecretsJson format. Push notifications are disabled.");
            return null;
        }
    }

    private sealed record AppSecretsPayload
    {
        public string FirebaseServiceAccountJson { get; init; } = default!;
    }
}
