using Eduriam.Application.Models.Shop;
using Eduriam.Application.Utilities;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class ShopMapper
{
    [MapperIgnoreTarget(nameof(ShopItemViewModel.Image))]
    [MapperIgnoreTarget(nameof(ShopItemViewModel.IsLocked))]
    [MapperIgnoreTarget(nameof(ShopItemViewModel.RemainingCount))]
    private partial ShopItemViewModel MapShopItemBase(ShopItem item);

    public ShopItemViewModel ToShopItemViewModel(ShopItem item, ShopItemImageModel image, bool isLocked, int remainingCount)
    {
        var vm = MapShopItemBase(item);
        vm.Image = image;
        vm.IsLocked = isLocked;
        vm.RemainingCount = remainingCount;
        return vm;
    }

    public UserOwnedShopItemModel ToUserOwnedShopItemModel(UserShopItem row)
    {
        var catalog = row.ShopItem;
        return new UserOwnedShopItemModel
        {
            Id = row.Id,
            ShopItemId = row.ShopItemId,
            ShopItemName = catalog.Name,
            Type = catalog.Type,
            Image = ShopItemImageJson.Parse(catalog.ImageJson),
            PurchasedAt = row.PurchasedAt,
            ConsumedAt = row.ConsumedAt
        };
    }
}
