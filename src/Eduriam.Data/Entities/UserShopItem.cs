using Eduriam.Data.Entities.Base;

namespace Eduriam.Data.Entities;

public class UserShopItem : EntityBase
{
    public int UserId { get; set; }
    public virtual User User { get; set; } = default!;

    public int ShopItemId { get; set; }
    public virtual ShopItem ShopItem { get; set; } = default!;

    public DateTime PurchasedAt { get; set; }
    public DateTime? ConsumedAt { get; set; }
}
