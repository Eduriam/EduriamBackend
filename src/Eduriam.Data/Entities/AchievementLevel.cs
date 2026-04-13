using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class AchievementLevel : EntityBase
{
    public int AchievementId { get; set; }
    public virtual Achievement Achievement { get; set; } = default!;
    public int Goal { get; set; }
    public int LevelOrder { get; set; }
}
