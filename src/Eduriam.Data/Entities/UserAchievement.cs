using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class UserAchievement : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public int AchievementId { get; set; }
    public virtual Achievement Achievement { get; set; } = default!;

    public DateTime UnlockedAt { get; set; }
}
