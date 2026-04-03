namespace Eduriam.Application.Models.Achievements;

public class UserAchievementModel
{
    public int AchievementId { get; set; }
    public string Key { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }
    public DateTime? UnlockedAt { get; set; }
}
