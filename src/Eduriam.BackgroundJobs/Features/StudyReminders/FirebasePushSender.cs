using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace Eduriam.BackgroundJobs.Features.StudyReminders;

internal sealed class FirebasePushSender(string serviceAccountJson, string appName)
{
    private readonly FirebaseMessaging _messaging = GetMessaging(serviceAccountJson, appName);

    public async Task<IReadOnlySet<string>> SendStudyReminderAsync(IReadOnlyList<string> tokens, CancellationToken cancellationToken)
        => await SendAsync(
            tokens,
            "Time to study",
            "Your planned study time is coming up. Let's keep the streak going.",
            PushNotificationType.StudyReminder,
            cancellationToken);

    public async Task<IReadOnlySet<string>> SendReminderSystemDisabledAsync(
        IReadOnlyList<string> tokens,
        int inactiveDays,
        CancellationToken cancellationToken)
        => await SendAsync(
            tokens,
            "Smart reminders turned off",
            $"You were inactive for {inactiveDays} days. Your smart notifications were turned off.",
            PushNotificationType.StudyReminderSystemDisabled,
            cancellationToken);

    private async Task<IReadOnlySet<string>> SendAsync(
        IReadOnlyList<string> tokens,
        string title,
        string body,
        PushNotificationType pushNotificationType,
        CancellationToken cancellationToken)
    {
        if (tokens.Count == 0)
            return new HashSet<string>();

        var message = new MulticastMessage
        {
            Tokens = tokens,
            Notification = new Notification
            {
                Title = title,
                Body = body
            },
            Data = new Dictionary<string, string>
            {
                ["type"] = pushNotificationType.ToString()
            }
        };

        var response = await _messaging.SendEachForMulticastAsync(message, cancellationToken);
        var invalidTokens = new HashSet<string>();

        for (var i = 0; i < response.Responses.Count; i++)
        {
            if (response.Responses[i].IsSuccess)
                continue;

            var errorCode = response.Responses[i].Exception.MessagingErrorCode;
            if (errorCode == MessagingErrorCode.Unregistered || errorCode == MessagingErrorCode.InvalidArgument)
                invalidTokens.Add(tokens[i]);
        }

        return invalidTokens;
    }

    private static FirebaseMessaging GetMessaging(string serviceAccountJson, string appName)
    {
        FirebaseApp? app = null;
        try
        {
            app = FirebaseApp.GetInstance(appName);
        }
        catch (ArgumentException)
        {
            // App with this name does not exist yet. It will be created below.
        }

        if (app is null)
        {
            app = FirebaseApp.Create(new AppOptions
            {
                Credential = CredentialFactory.FromJson<ServiceAccountCredential>(serviceAccountJson).ToGoogleCredential()
            }, appName);
        }

        return FirebaseMessaging.GetMessaging(app);
    }
}
