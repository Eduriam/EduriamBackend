using System.Text.Json.Serialization;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Notices;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]
[JsonDerivedType(typeof(StreakMilestoneNoticeModel), (int)NoticeType.STREAK_MILESTONE)]
[JsonDerivedType(typeof(StreakLostNoticeModel), (int)NoticeType.STREAK_LOST)]
[JsonDerivedType(typeof(StreakSavedNoticeModel), (int)NoticeType.STREAK_SAVED)]
[JsonDerivedType(typeof(LeaguePromotedNoticeModel), (int)NoticeType.LEAGUE_PROMOTED)]
[JsonDerivedType(typeof(LeagueDemotedNoticeModel), (int)NoticeType.LEAGUE_DEMOTED)]
[JsonDerivedType(typeof(AchievementEarnedNoticeModel), (int)NoticeType.ACHIEVEMENT_EARNED)]
[JsonDerivedType(typeof(ChestRewardNoticeModel), (int)NoticeType.CHEST_REWARD)]
[JsonDerivedType(typeof(FreeTrialNoticeModel), (int)NoticeType.FREE_TRIAL)]
[JsonDerivedType(typeof(FreeTrialEndNoticeModel), (int)NoticeType.FREE_TRIAL_END)]
[JsonDerivedType(typeof(CourseCompletedNoticeModel), (int)NoticeType.COURSE_COMPLETED)]
public abstract class NoticeModel
{
    public int Id { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? ActiveFrom { get; set; }
    public abstract NoticeType Type { get; }
}

public sealed class StreakMilestoneNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.STREAK_MILESTONE;
    public int StreakDays { get; set; }
}

public sealed class StreakLostNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.STREAK_LOST;
    public int PreviousStreakDays { get; set; }
}

public sealed class StreakSavedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.STREAK_SAVED;
    public int StreakDays { get; set; }
    public int FreezesLeft { get; set; }
}

public sealed class LeaguePromotedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.LEAGUE_PROMOTED;
    public LeagueType League { get; set; }
}

public sealed class LeagueDemotedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.LEAGUE_DEMOTED;
    public LeagueType League { get; set; }
}

public sealed class AchievementEarnedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.ACHIEVEMENT_EARNED;
    public int AchievementId { get; set; }
    public string Title { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string BadgeIconName { get; set; } = default!;
}

public sealed class ChestRewardNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.CHEST_REWARD;
    public int UserChestId { get; set; }
    public int LessonId { get; set; }
    public int ChestId { get; set; }
    public string ChestName { get; set; } = string.Empty;
    public int Reward { get; set; }
}

public sealed class FreeTrialNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.FREE_TRIAL;
}

public sealed class FreeTrialEndNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.FREE_TRIAL_END;
    public int? DaysLeft { get; set; }
}

public sealed class CourseCompletedNoticeModel : NoticeModel
{
    public override NoticeType Type => NoticeType.COURSE_COMPLETED;
    public string ProductName { get; set; } = default!;
}
