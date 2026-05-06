using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Shop;

public class ShopItemViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public ShopItemType Type { get; set; }
    public ShopItemImageModel Image { get; set; } = default!;
    public bool IsLocked { get; set; }
    public int AvailableToPurchase { get; set; }
    public int? RequiredAchievementId { get; set; }
    public int MaxPurchasesPerUser { get; set; }
    public int RemainingCount { get; set; }
}
