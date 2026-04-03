using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Shop;
using Eduriam.Application.Utilities;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class ShopService(AppDbContext dbContext, ICurrentUserContext userContext, ShopMapper shopMapper,
    INoticeService noticeService) : IShopService
{
    public async Task<IReadOnlyList<ShopItemViewModel>> GetItemsAsync()
    {
        var userId = userContext.UserId;
        var unlockedAchievementIds = await dbContext.UserAchievements
            .AsNoTracking()
            .Where(ua => ua.UserId == userId)
            .Select(ua => ua.AchievementId)
            .ToListAsync();

        var unlockedSet = unlockedAchievementIds.ToHashSet();
        var purchaseCounts = await dbContext.UserShopItems
            .AsNoTracking()
            .Where(i => i.UserId == userId)
            .GroupBy(i => i.ShopItemId)
            .Select(g => new { ShopItemId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(e => e.ShopItemId, e => e.Count);

        var items = await dbContext.ShopItems
            .AsNoTracking()
            .OrderBy(s => s.Id)
            .ToListAsync();

        var result = new List<ShopItemViewModel>(items.Count);
        foreach (var item in items)
        {
            var image = ShopItemImageJson.Parse(item.ImageJson);
            var requiredId = item.RequiredAchievementId;
            var isLocked = requiredId.HasValue && !unlockedSet.Contains(requiredId.Value);
            purchaseCounts.TryGetValue(item.Id, out var purchaseCount);
            var remaining = item.MaxPurchasesPerUser is int cap
                ? Math.Max(0, cap - purchaseCount)
                : int.MaxValue;
            result.Add(shopMapper.ToShopItemViewModel(item, image, isLocked, remaining));
        }

        return result;
    }

    public async Task<IReadOnlyList<UserOwnedShopItemModel>> GetMyShopItemsAsync()
    {
        var userId = userContext.UserId;
        var rows = await dbContext.UserShopItems
            .AsNoTracking()
            .Where(i => i.UserId == userId)
            .Include(i => i.ShopItem)
            .OrderByDescending(i => i.PurchasedAt)
            .ThenBy(i => i.Id)
            .ToListAsync();

        return rows
            .Select(shopMapper.ToUserOwnedShopItemModel)
            .ToList();
    }

    public async Task PurchaseAsync(int shopItemId)
    {
        var userId = userContext.UserId;
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        var shopItem = await dbContext.ShopItems.FirstOrDefaultAsync(s => s.Id == shopItemId)
            ?? throw new NotFoundException(ErrorCodes.ShopItemNotFound);

        if (shopItem.RequiredAchievementId is int reqId)
        {
            var hasAchievement = await dbContext.UserAchievements
                .AnyAsync(ua => ua.UserId == userId && ua.AchievementId == reqId);
            if (!hasAchievement)
                throw new HandledException(ErrorCodes.ShopItemNotUnlocked);
        }

        var purchaseCount = await dbContext.UserShopItems
            .CountAsync(i => i.UserId == userId && i.ShopItemId == shopItemId);
        if (shopItem.MaxPurchasesPerUser is int max && purchaseCount >= max)
            throw new HandledException(ErrorCodes.PurchaseLimitReached);

        if (user.Balance < shopItem.Price)
            throw new HandledException(ErrorCodes.InsufficientBalance);

        user.Balance -= shopItem.Price;
        var row = new UserShopItem
        {
            UserId = userId,
            ShopItemId = shopItemId,
            PurchasedAt = DateTime.UtcNow
        };
        dbContext.UserShopItems.Add(row);
        await dbContext.SaveChangesAsync();
    }

    public async Task ConsumeStreakFreezeAsync(int userShopItemId)
    {
        var userId = userContext.UserId;
        var row = await dbContext.UserShopItems
            .Include(i => i.ShopItem)
            .FirstOrDefaultAsync(i => i.Id == userShopItemId && i.UserId == userId)
            ?? throw new NotFoundException(ErrorCodes.UserShopItemNotFound);

        if (row.ShopItem.Type != ShopItemType.StreakFreeze)
            throw new HandledException(ErrorCodes.ShopConsumeWrongItemType);

        if (row.ConsumedAt.HasValue)
            throw new HandledException(ErrorCodes.StreakFreezeAlreadyConsumed);

        row.ConsumedAt = DateTime.UtcNow;

        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.UserNotFound);
        var today = DateTime.UtcNow.Date;
        var last = user.LastSessionDate?.Date;
        if (last != null && today > last.Value.AddDays(1))
            user.LastSessionDate = today.AddDays(-1);

        await dbContext.SaveChangesAsync();

        var freezesLeft = await GetStreakFreezesLeftAsync(userId);
        await noticeService.TryAddStreakSavedNoticeAsync(userId, user.Streak, freezesLeft);
    }

    private Task<int> GetStreakFreezesLeftAsync(int userId)
    {
        return dbContext.UserShopItems
            .CountAsync(i => i.UserId == userId && i.ConsumedAt == null && i.ShopItem.Type == ShopItemType.StreakFreeze);
    }
}
