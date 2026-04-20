using Eduriam.Application.Models.Common;

namespace Eduriam.Application.Models.Users.Patch;

public class NotificationPreferencesPatchModel
{
    public Optional<bool?> DailyPractice { get; set; }
    public Optional<bool?> StreakFreezeUsed { get; set; }
    public Optional<bool?> LeaderboardStatus { get; set; }
    public Optional<bool?> NewFollower { get; set; }
    public Optional<bool?> FriendActivity { get; set; }
    public Optional<bool?> SmartStudyReminderEnabled { get; set; }
}

