namespace Eduriam.Notifications.Push;

public static class PushMessages
{
    public static PushNotificationMessage StudyReminder()
        => new(
            "Time to study",
            "Your planned study time is coming up. Let's keep the streak going.",
            PushNotificationType.StudyReminder);

    public static PushNotificationMessage StudyReminderSystemDisabled(int inactiveDays)
        => new(
            "Smart reminders turned off",
            $"You were inactive for {inactiveDays} days. Your smart notifications were turned off.",
            PushNotificationType.StudyReminderSystemDisabled);

    public static PushNotificationMessage StreakFreezeUsed()
        => new(
            "Streak freeze used",
            "Your streak freeze was used. Time to study and protect your streak.",
            PushNotificationType.StreakFreezeUsed);

    public static PushNotificationMessage LeaderboardDemotionRisk()
        => new(
            "League warning",
            "You are currently in the demotion zone. Earn points now to stay in your league.",
            PushNotificationType.LeaderboardDemotionRisk);

    public static PushNotificationMessage NewFollower(string followerName)
        => new(
            "New follower",
            $"Uživatel {followerName} tě začal sledovat",
            PushNotificationType.NewFollower);
}
