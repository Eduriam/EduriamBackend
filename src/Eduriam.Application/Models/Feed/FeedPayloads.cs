using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Feed;

public sealed class StreakMilestoneFeedPayload
{
    public int Streak { get; set; }
}

public sealed class AchievementEarnedFeedPayload
{
    public int AchievementId { get; set; }
}

public sealed class LeaguePromotedFeedPayload
{
    public LeaderboardLeague League { get; set; }
}

public sealed class CourseCompletedFeedPayload
{
    public string ProductName { get; set; } = default!;
}
