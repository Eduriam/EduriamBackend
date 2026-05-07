using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;

namespace Eduriam.Notifications.Push;

public sealed class FirebasePushSender(string serviceAccountJson, string appName)
{
    private readonly FirebaseMessaging _messaging = GetMessaging(serviceAccountJson, appName);

    public async Task<IReadOnlySet<string>> SendAsync(
        IReadOnlyList<string> tokens,
        PushNotificationMessage message,
        CancellationToken cancellationToken)
    {
        if (tokens.Count == 0)
            return new HashSet<string>();

        var multicastMessage = new MulticastMessage
        {
            Tokens = tokens,
            Notification = new Notification
            {
                Title = message.Title,
                Body = message.Body
            },
            Data = new Dictionary<string, string>
            {
                ["type"] = message.Type.ToString()
            }
        };

        var response = await _messaging.SendEachForMulticastAsync(multicastMessage, cancellationToken);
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
