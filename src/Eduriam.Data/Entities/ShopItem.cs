using Eduriam.Data.Entities.Base;
using Eduriam.Data.Enums;

namespace Eduriam.Data.Entities;

public class ShopItem : EntityBase
{
    public const int NameMaxLength = 200;

    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public ShopItemType Type { get; set; }

    public string ImageJson { get; set; } = default!;

    public int? RequiredAchievementId { get; set; }
    public virtual Achievement? RequiredAchievement { get; set; }

    public int? MaxPurchasesPerUser { get; set; }

    public virtual ICollection<UserShopItem> UserShopItems { get; set; } = [];
}
