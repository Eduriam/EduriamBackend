using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Shop;

public class UserOwnedShopItemModel
{
    public int Id { get; set; }
    public int ShopItemId { get; set; }
    public string ShopItemName { get; set; } = default!;
    public ShopItemType Type { get; set; }
    public ShopItemImageModel Image { get; set; } = default!;
    public DateTime PurchasedAt { get; set; }
    public DateTime? ConsumedAt { get; set; }
}
