using Eduriam.Application.Services;

namespace Eduriam.Api.IntegrationTests.TestDoubles;

public sealed class TestPushNotificationService : IPushNotificationService
{
    private readonly object _lock = new();
    private readonly List<NewFollowerNotification> _newFollowerNotifications = [];

    public IReadOnlyList<NewFollowerNotification> NewFollowerNotifications
    {
        get
        {
            lock (_lock)
            {
                return _newFollowerNotifications.ToList();
            }
        }
    }

    public NewFollowerNotification? LastNewFollowerNotification
    {
        get
        {
            lock (_lock)
            {
                return _newFollowerNotifications.LastOrDefault();
            }
        }
    }

    public Task SendNewFollowerNotificationAsync(int followedUserId, string followerName, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            _newFollowerNotifications.Add(new NewFollowerNotification(followedUserId, followerName));
        }

        return Task.CompletedTask;
    }

    public void Clear()
    {
        lock (_lock)
        {
            _newFollowerNotifications.Clear();
        }
    }

    public sealed record NewFollowerNotification(int FollowedUserId, string FollowerName);
}
