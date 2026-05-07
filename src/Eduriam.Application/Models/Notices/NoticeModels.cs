using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Notices;

public abstract class NoticeModel
{
    public int Id { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? ActiveFrom { get; set; }
    public abstract NoticeType Type { get; }
}

public sealed class StreakMilestoneNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.StreakMilestone;
    public int StreakDays { get; set; }
}

public sealed class StreakLostNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.StreakLost;
    public int PreviousStreakDays { get; set; }
}

public sealed class StreakSavedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.StreakSaved;
    public int StreakDays { get; set; }
    public int FreezesLeft { get; set; }
}

public sealed class LeaguePromotedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.LeaguePromoted;
    public LeagueType League { get; set; }
}

public sealed class LeagueDemotedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.LeagueDemoted;
    public LeagueType League { get; set; }
}

public sealed class AchievementEarnedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.AchievementEarned;
    public int AchievementId { get; set; }
    public AchievementType AchievementType { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string BadgeIconName { get; set; } = default!;
}

public sealed class ChestRewardNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.ChestReward;
    public int UserChestId { get; set; }
    public int LessonId { get; set; }
    public int ChestId { get; set; }
    public string ChestName { get; set; } = string.Empty;
    public int Reward { get; set; }
}

public sealed class FreeTrialNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.FreeTrial;
}

public sealed class FreeTrialEndNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.FreeTrialEnd;
    public int? DaysLeft { get; set; }
}

public sealed class CourseCompletedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.CourseCompleted;
    public string ProductName { get; set; } = default!;
}
