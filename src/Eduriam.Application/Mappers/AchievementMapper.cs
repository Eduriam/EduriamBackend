using Eduriam.Application.Models.Achievements;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class AchievementMapper
{
    public UserAchievementModel ToUserAchievementModel(Achievement achievement, IReadOnlyList<AchievementLevel> levels,
        UserAchievement? ua)
        => MapToUserAchievementModel(BuildSnapshot(achievement, levels, ua));

    private static AchievementProgressSnapshot BuildSnapshot(Achievement achievement, IReadOnlyList<AchievementLevel> levels,
        UserAchievement? ua)
    {
        var ordered = levels.OrderBy(l => l.LevelOrder).ToList();
        var maxLevelOrder = ordered.Count == 0 ? 0 : ordered[^1].LevelOrder;
        var currentValue = ua?.CurrentValue ?? 0;

        var currentLevel = 0;
        if (ua?.HighestAchievementLevelId is int hid)
        {
            var hl = ordered.FirstOrDefault(l => l.Id == hid);
            if (hl is not null)
                currentLevel = hl.LevelOrder;
        }

        var next = ordered.FirstOrDefault(l => l.LevelOrder == currentLevel + 1);
        int? goal;
        if (maxLevelOrder > 0 && currentLevel >= maxLevelOrder)
        {
            goal = ordered[^1].Goal;
        }
        else if (next is not null)
        {
            goal = next.Goal;
        }
        else
        {
            goal = null;
        }

        var achievedGoal = currentLevel <= 0
            ? 0
            : ordered.FirstOrDefault(l => l.LevelOrder == currentLevel)?.Goal ?? 0;

        return new AchievementProgressSnapshot(
            ua?.Id,
            achievement.Id,
            achievement.Type,
            maxLevelOrder,
            currentLevel,
            currentValue,
            ua?.AchievedAt,
            achievedGoal,
            goal);
    }

    private static UserAchievementModel MapToUserAchievementModel(AchievementProgressSnapshot source)
        => new()
        {
            UserAchievementId = source.UserAchievementId,
            AchievementId = source.AchievementId,
            Type = source.Type,
            AchievementMaxLevel = source.AchievementMaxLevel,
            CurrentLevel = source.CurrentLevel,
            CurrentValue = source.CurrentValue,
            AchievedAt = source.AchievedAt,
            AchievedGoal = source.AchievedGoal,
            NextGoal = source.NextGoal,
        };
}

internal sealed record AchievementProgressSnapshot(
    int? UserAchievementId,
    int AchievementId,
    AchievementType Type,
    int AchievementMaxLevel,
    int CurrentLevel,
    int CurrentValue,
    DateTime? AchievedAt,
    int AchievedGoal,
    int? NextGoal);
