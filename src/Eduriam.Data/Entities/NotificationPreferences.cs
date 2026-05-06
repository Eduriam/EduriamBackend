using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class NotificationPreferences : EntityBase
{
    public int PreferenceId { get; set; }
    public virtual Preferences Preferences { get; set; } = default!;
    public bool StreakFreezeUsed { get; set; } = true;
    public bool LeaderboardStatus { get; set; } = true;
    public bool NewFollower { get; set; } = true;
    public bool SmartStudyReminderEnabled { get; set; } = true;
    public bool SmartStudyReminderSystemEnabled { get; set; } = true;
}
