using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Achievements;

public class UserAchievementModel
{
    public int? UserAchievementId { get; set; }
    public int AchievementId { get; set; }
    public AchievementType Type { get; set; }
    public int AchievementMaxLevel { get; set; }
    public int CurrentLevel { get; set; }
    public int CurrentValue { get; set; }
    public DateTime? AchievedAt { get; set; }
    public int? AchievedGoal { get; set; }
    public int? NextGoal { get; set; }
}
