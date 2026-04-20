using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace Eduriam.BackgroundJobs.Features.StudyReminders;

internal sealed class FirebasePushSender(string serviceAccountJson)
{
    private const string FirebaseAppName = "eduriam-background-jobs";
    private const PushNotificationType ReminderType = PushNotificationType.StudyReminder;
    private readonly FirebaseMessaging _messaging = GetMessaging(serviceAccountJson);

    public async Task<IReadOnlySet<string>> SendStudyReminderAsync(IReadOnlyList<string> tokens, CancellationToken cancellationToken)
    {
        if (tokens.Count == 0)
            return new HashSet<string>();

        var message = new MulticastMessage
        {
            Tokens = tokens,
            Notification = new Notification
            {
                Title = "Time to study",
                Body = "Your planned study time is coming up. Let's keep the streak going."
            },
            Data = new Dictionary<string, string>
            {
                ["type"] = ReminderType.ToString()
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

    private static FirebaseMessaging GetMessaging(string serviceAccountJson)
    {
        FirebaseApp app;
        try
        {
            app = FirebaseApp.GetInstance(FirebaseAppName);
        }
        catch (ArgumentException)
        {
            app = FirebaseApp.Create(new AppOptions
            {
                Credential = CredentialFactory.FromJson<ServiceAccountCredential>(serviceAccountJson).ToGoogleCredential()
            }, FirebaseAppName);
        }

        return FirebaseMessaging.GetMessaging(app);
    }
}
