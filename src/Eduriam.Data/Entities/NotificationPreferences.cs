using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class NotificationPreferences : EntityBase
{
    public const int MaxStudyReminderMinutesBefore = 18 * 60;

    public int PreferenceId { get; set; }
    public virtual Preferences Preferences { get; set; } = default!;

    public bool DailyPractice { get; set; }
    public bool StreakFreezeUsed { get; set; }
    public bool LeaderboardStatus { get; set; }
    public bool NewFollower { get; set; }
    public bool FriendActivity { get; set; }
    public int? StudyReminderMinutesBefore { get; set; }
}
