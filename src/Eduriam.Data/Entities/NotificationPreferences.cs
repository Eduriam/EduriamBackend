using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class NotificationPreferences : EntityBase
{
    public int PreferenceId { get; set; }
    public virtual Preferences Preferences { get; set; } = default!;
    public bool StreakFreezeUsed { get; set; }
    public bool LeaderboardStatus { get; set; }
    public bool NewFollower { get; set; }
    public bool SmartStudyReminderEnabled { get; set; }
    public bool SmartStudyReminderSystemEnabled { get; set; } = true;
}
