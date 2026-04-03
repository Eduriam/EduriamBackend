using Eduriam.Application.Models.Shop;

namespace Eduriam.Application.Services;

public interface IShopService
{
    Task<IReadOnlyList<ShopItemViewModel>> GetItemsAsync();
    Task<IReadOnlyList<UserOwnedShopItemModel>> GetMyShopItemsAsync();
    Task PurchaseAsync(int shopItemId);
    Task ConsumeStreakFreezeAsync(int userShopItemId);
}
