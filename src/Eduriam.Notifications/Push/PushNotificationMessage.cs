namespace Eduriam.Notifications.Push;

public sealed record PushNotificationMessage(string Title, string Body, PushNotificationType Type);
