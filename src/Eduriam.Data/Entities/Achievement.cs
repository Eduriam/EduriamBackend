using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class Achievement : EntityBase
{
    public const int KeyMaxLength = 128;
    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 2000;
    public const int ThumbnailUrlMaxLength = 2048;

    public string Key { get; set; } = default!;
    public string Name { get; set; } = default!;
    public string Description { get; set; } = default!;
    public string? ThumbnailUrl { get; set; }

    public virtual ICollection<UserAchievement> UserAchievements { get; set; } = [];
    public virtual ICollection<ShopItem> ShopItemsRequiringThis { get; set; } = [];
}
