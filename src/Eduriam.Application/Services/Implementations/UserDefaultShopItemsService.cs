using Eduriam.Application.Models.Shop;
using Eduriam.Application.Utilities;
using Eduriam.Data;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserDefaultShopItemsService(AppDbContext dbContext) : IUserDefaultShopItemsService
{
    public async Task GrantDefaultsAsync(int userId)
    {
        var ownedShopItemIds = await dbContext.UserShopItems
            .Where(i => i.UserId == userId)
            .Select(i => i.ShopItemId)
            .ToHashSetAsync();

        var avatarItems = await dbContext.ShopItems
            .AsNoTracking()
            .Where(i => i.Type == ShopItemType.AvatarCosmetic)
            .Select(i => new { i.Id, i.ImageJson })
            .ToListAsync();

        var now = DateTime.UtcNow;
        var defaultItemsToGrant = avatarItems
            .Where(i => !ownedShopItemIds.Contains(i.Id))
            .Where(i => TryParseImage(i.ImageJson, out var image) && IsDefaultAvatarItem(image))
            .Select(i => new UserShopItem
            {
                UserId = userId,
                ShopItemId = i.Id,
                PurchasedAt = now
            })
            .ToList();

        if (defaultItemsToGrant.Count == 0)
            return;

        dbContext.UserShopItems.AddRange(defaultItemsToGrant);
    }

    private static bool IsDefaultAvatarItem(ShopItemImageModel image)
    {
        if (image.Kind != ShopImageKind.Avatar || image.Avatar is null)
            return false;

        var avatar = image.Avatar;
        return avatar.Eyes == ShopAvatarDefaults.Eyes
               || avatar.Expression == ShopAvatarDefaults.Expression
               || avatar.Hair == ShopAvatarDefaults.Hair
               || avatar.Accessories == ShopAvatarDefaults.Accessories
               || avatar.Beard == ShopAvatarDefaults.Beard
               || avatar.Headwear == ShopAvatarDefaults.Headwear
               || avatar.Clothing == ShopAvatarDefaults.Clothing;
    }

    private static bool TryParseImage(string json, out ShopItemImageModel image)
    {
        try
        {
            image = ShopItemImageJson.Parse(json);
            return true;
        }
        catch (HandledException ex) when (ex.Code == ErrorCodes.Shop.ShopItemInvalidImage)
        {
            image = null!;
            return false;
        }
    }
}
