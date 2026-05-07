namespace Eduriam.Application.Services;

public interface IPushNotificationService
{
    Task SendNewFollowerNotificationAsync(int followedUserId, string followerName, CancellationToken cancellationToken = default);
}
