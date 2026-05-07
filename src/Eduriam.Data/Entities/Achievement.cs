using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class Achievement : EntityBase
{
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;

    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;

    public AchievementType Type { get; set; }

    public virtual ICollection<AchievementLevel> Levels { get; set; } = [];
    public virtual ICollection<UserAchievement> UserAchievements { get; set; } = [];
    public virtual ICollection<ShopItem> ShopItemsRequiringThis { get; set; } = [];
}
