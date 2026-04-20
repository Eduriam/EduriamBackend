namespace Eduriam.Application.Models.Users;

public class NotificationPreferencesModel
{
    public bool DailyPractice { get; set; }
    public bool StreakFreezeUsed { get; set; }
    public bool LeaderboardStatus { get; set; }
    public bool NewFollower { get; set; }
    public bool FriendActivity { get; set; }
    public int? StudyReminderMinutesBefore { get; set; }
}
