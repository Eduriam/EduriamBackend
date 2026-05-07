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
        var afterNext = ordered.FirstOrDefault(l => l.LevelOrder == currentLevel + 2);
        var currentLevelRow = currentLevel <= 0 ? null : ordered.FirstOrDefault(l => l.LevelOrder == currentLevel);

        int? goal;
        int? nextLevelGoal;
        if (maxLevelOrder > 0 && currentLevel >= maxLevelOrder)
        {
            goal = ordered[^1].Goal;
            nextLevelGoal = null;
        }
        else if (next is not null)
        {
            goal = next.Goal;
            nextLevelGoal = afterNext?.Goal;
        }
        else
        {
            goal = null;
            nextLevelGoal = null;
        }

        var progress = ComputeProgressToNextLevel(currentValue, currentLevelRow?.Goal ?? 0, next?.Goal, currentLevel, maxLevelOrder);

        return new AchievementProgressSnapshot(
            ua?.Id,
            achievement.Id,
            achievement.Type,
            maxLevelOrder,
            currentLevel,
            progress,
            ua?.AchievedAt,
            goal,
            nextLevelGoal,
            currentValue);
    }

    private static int ComputeProgressToNextLevel(int currentValue, int prevGoal, int? nextGoal, int currentLevel, int maxLevelOrder)
    {
        if (maxLevelOrder == 0)
            return 0;

        if (currentLevel >= maxLevelOrder)
            return 100;

        if (nextGoal is not int ng)
            return 0;

        var denom = ng - prevGoal;
        if (denom <= 0)
            return currentValue >= ng ? 100 : 0;

        var ratio = (currentValue - prevGoal) / (double)denom;
        var pct = (int)Math.Floor(ratio * 100d);
        return Math.Clamp(pct, 0, 100);
    }

    private static UserAchievementModel MapToUserAchievementModel(AchievementProgressSnapshot source)
        => new()
        {
            UserAchievementId = source.UserAchievementId,
            AchievementId = source.AchievementId,
            Type = source.Type,
            AchievementMaxLevel = source.AchievementMaxLevel,
            CurrentLevel = source.CurrentLevel,
            Progress = source.Progress,
            AchievedAt = source.AchievedAt,
            Goal = source.Goal,
            NextLevelGoal = source.NextLevelGoal,
        };
}

internal sealed record AchievementProgressSnapshot(
    int? UserAchievementId,
    int AchievementId,
    AchievementType Type,
    int AchievementMaxLevel,
    int CurrentLevel,
    int Progress,
    DateTime? AchievedAt,
    int? Goal,
    int? NextLevelGoal,
    int CurrentValue);
