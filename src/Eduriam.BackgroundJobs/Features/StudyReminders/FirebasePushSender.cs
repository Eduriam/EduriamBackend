using Eduriam.Notifications.Push;

namespace Eduriam.BackgroundJobs.Features.StudyReminders;

internal sealed class FirebasePushSender(string serviceAccountJson, string appName)
{
    private readonly Notifications.Push.FirebasePushSender _sender = new(serviceAccountJson, appName);

    public async Task<IReadOnlySet<string>> SendStudyReminderAsync(IReadOnlyList<string> tokens, CancellationToken cancellationToken)
        => await _sender.SendAsync(tokens, PushMessages.StudyReminder(), cancellationToken);

    public async Task<IReadOnlySet<string>> SendReminderSystemDisabledAsync(
        IReadOnlyList<string> tokens,
        int inactiveDays,
        CancellationToken cancellationToken)
        => await _sender.SendAsync(tokens, PushMessages.StudyReminderSystemDisabled(inactiveDays), cancellationToken);

    public async Task<IReadOnlySet<string>> SendStreakFreezeUsedAsync(IReadOnlyList<string> tokens, CancellationToken cancellationToken)
        => await _sender.SendAsync(tokens, PushMessages.StreakFreezeUsed(), cancellationToken);

    public async Task<IReadOnlySet<string>> SendLeaderboardDemotionRiskAsync(IReadOnlyList<string> tokens, CancellationToken cancellationToken)
        => await _sender.SendAsync(tokens, PushMessages.LeaderboardDemotionRisk(), cancellationToken);

    public async Task<IReadOnlySet<string>> SendNewFollowerAsync(
        IReadOnlyList<string> tokens,
        string followerName,
        CancellationToken cancellationToken)
        => await _sender.SendAsync(tokens, PushMessages.NewFollower(followerName), cancellationToken);
}
