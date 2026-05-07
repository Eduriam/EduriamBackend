namespace Eduriam.Notifications.Push;

public static class PushMessages
{
    public static PushNotificationMessage StudyReminder()
        => new(
            "Čas na studium",
            "Blíží se tvůj plánovaný čas studia. Pojďme udržet sérii.",
            PushNotificationType.StudyReminder);

    public static PushNotificationMessage StudyReminderSystemDisabled(int inactiveDays)
        => new(
            "Chytrá připomenutí vypnuta",
            $"Byl(a) jsi neaktivní {inactiveDays} dní. Chytrá upozornění jsme vypnuli.",
            PushNotificationType.StudyReminderSystemDisabled);

    public static PushNotificationMessage StreakFreezeUsed()
        => new(
            "Zmrazení série použito",
            "Použil(a) se ti „freeze“ série. Je čas studovat a ochránit si sérii.",
            PushNotificationType.StreakFreezeUsed);

    public static PushNotificationMessage LeaderboardDemotionRisk()
        => new(
            "Upozornění ligy",
            "Aktuálně jsi v pásmu sestupu. Získej body teď hned, ať v lize zůstaneš.",
            PushNotificationType.LeaderboardDemotionRisk);

    public static PushNotificationMessage NewFollower(string followerName)
        => new(
            "Nový sledující",
            $"Začal tě sledovat uživatel {followerName}.",
            PushNotificationType.NewFollower);
}
