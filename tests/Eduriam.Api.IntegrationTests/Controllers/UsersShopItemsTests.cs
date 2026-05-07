using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Errors;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Api.IntegrationTests.Controllers;

public sealed class UsersShopItemsTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    private const int SeededAvatarShopItemId = 1002;
    private const decimal SeededAvatarShopItemPrice = 300m;

    [SkippableFact]
    public async Task PurchaseShopItem_WhenInsufficientBalance_Returns400WithInsufficientBalanceCode()
    {
        // Arrange
        var (_, auth) = await SignUpAndConfirmAsync($"shop_{Guid.NewGuid():N}@example.com", "Password_123", "Test User");
        SetBearerToken(auth.AccessToken);

        // Act
        var response = await Client!.PostAsync($"/api/users/me/shop-items/{SeededAvatarShopItemId}", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Shop.InsufficientBalance);
    }

    [SkippableFact]
    public async Task PurchaseShopItem_WhenSufficientBalance_Returns204_DebitsBalance_AndInsertsUserShopItem()
    {
        // Arrange
        var (userId, auth) = await SignUpAndConfirmAsync($"shop_{Guid.NewGuid():N}@example.com", "Password_123", "Test User");
        SetBearerToken(auth.AccessToken);

        await WithDbContextAsync(async db =>
        {
            var user = await db.Users.FirstAsync(u => u.Id == userId);
            user.Balance = 500m;
            await db.SaveChangesAsync();
        });

        // Act
        var response = await Client!.PostAsync($"/api/users/me/shop-items/{SeededAvatarShopItemId}", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        await WithDbContextAsync(async db =>
        {
            var user = await db.Users.AsNoTracking().FirstAsync(u => u.Id == userId);
            user.Balance.Should().Be(500m - SeededAvatarShopItemPrice);

            var purchases = await db.UserShopItems.AsNoTracking()
                .Where(i => i.UserId == userId && i.ShopItemId == SeededAvatarShopItemId)
                .ToListAsync();
            purchases.Should().HaveCount(1);
        });
    }

    [SkippableFact]
    public async Task PurchaseShopItem_WhenShopItemDoesNotExist_Returns404WithShopItemNotFoundCode()
    {
        // Arrange
        var (_, auth) = await SignUpAndConfirmAsync($"shop_{Guid.NewGuid():N}@example.com", "Password_123", "Test User");
        SetBearerToken(auth.AccessToken);

        // Act
        var response = await Client!.PostAsync("/api/users/me/shop-items/999999", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Shop.ShopItemNotFound);
    }

    [SkippableFact]
    public async Task PurchaseShopItem_WhenAchievementLockedAndNotUnlocked_Returns400WithShopItemNotUnlockedCode()
    {
        // Arrange
        var (userId, auth) = await SignUpAndConfirmAsync($"shop_{Guid.NewGuid():N}@example.com", "Password_123", "Test User");
        SetBearerToken(auth.AccessToken);

        var lockedShopItemId = await SeedAchievementLockedShopItemAsync(price: 0m);

        await WithDbContextAsync(async db =>
        {
            var user = await db.Users.FirstAsync(u => u.Id == userId);
            user.Balance = 1000m;
            await db.SaveChangesAsync();
        });

        // Act
        var response = await Client!.PostAsync($"/api/users/me/shop-items/{lockedShopItemId}", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Shop.ShopItemNotUnlocked);
    }

    private async Task<int> SeedAchievementLockedShopItemAsync(decimal price)
    {
        return await WithDbContextAsync(async db =>
        {
            var seededAchievementId = await db.Achievements.AsNoTracking()
                .OrderBy(a => a.Id)
                .Select(a => a.Id)
                .FirstAsync();

            var shopItem = new ShopItem
            {
                Name = $"Locked-Item-{Guid.NewGuid():N}",
                Price = price,
                Type = ShopItemType.AvatarCosmetic,
                ImageJson = "{}",
                RequiredAchievementId = seededAchievementId,
                MaxPurchasesPerUser = 1,
            };
            db.ShopItems.Add(shopItem);
            await db.SaveChangesAsync();

            return shopItem.Id;
        });
    }
}
