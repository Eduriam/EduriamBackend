using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class UserDefaultShopItemsServiceTests
{
    private const string DefaultEyesAvatarImageJson = """{"id":"def-eyes","kind":1,"avatar":{"eyes":0}}""";

    private static async Task ClearShopCatalogAsync(TestAppDbContext db)
    {
        db.UserShopItems.RemoveRange(await db.UserShopItems.ToListAsync());
        db.ShopItems.RemoveRange(await db.ShopItems.ToListAsync());
        await db.SaveChangesAsync();
    }

    [Fact]
    public async Task GrantDefaultsAsync_AddsDefaultAvatarCosmetic_WhenUserDoesNotOwnIt()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await ClearShopCatalogAsync(db);
        db.ShopItems.Add(new ShopItem
        {
            Id = 92001,
            Name = "Default eyes",
            Price = 0m,
            Type = ShopItemType.AvatarCosmetic,
            ImageJson = DefaultEyesAvatarImageJson,
            MaxPurchasesPerUser = 1
        });
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var service = new UserDefaultShopItemsService(db);

        // Act
        await service.GrantDefaultsAsync(1);
        await db.SaveChangesAsync();

        // Assert
        var owned = await db.UserShopItems.Where(x => x.UserId == 1 && x.ShopItemId == 92001).ToListAsync();
        owned.Should().ContainSingle();
    }

    [Fact]
    public async Task GrantDefaultsAsync_SkipsItemsAlreadyOwned()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await ClearShopCatalogAsync(db);
        db.ShopItems.Add(new ShopItem
        {
            Id = 92002,
            Name = "Default eyes 2",
            Price = 0m,
            Type = ShopItemType.AvatarCosmetic,
            ImageJson = DefaultEyesAvatarImageJson,
            MaxPurchasesPerUser = 1
        });
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        db.UserShopItems.Add(new UserShopItem { UserId = 1, ShopItemId = 92002, PurchasedAt = DateTime.UtcNow.AddDays(-1) });
        await db.SaveChangesAsync();
        var service = new UserDefaultShopItemsService(db);

        // Act
        await service.GrantDefaultsAsync(1);
        await db.SaveChangesAsync();

        // Assert
        (await db.UserShopItems.CountAsync(x => x.UserId == 1 && x.ShopItemId == 92002)).Should().Be(1);
    }

    [Fact]
    public async Task GrantDefaultsAsync_IsIdempotent_WhenCalledTwice()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await ClearShopCatalogAsync(db);
        db.ShopItems.Add(new ShopItem
        {
            Id = 92003,
            Name = "Default eyes 3",
            Price = 0m,
            Type = ShopItemType.AvatarCosmetic,
            ImageJson = DefaultEyesAvatarImageJson,
            MaxPurchasesPerUser = 1
        });
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var service = new UserDefaultShopItemsService(db);

        // Act
        await service.GrantDefaultsAsync(1);
        await db.SaveChangesAsync();
        await service.GrantDefaultsAsync(1);
        await db.SaveChangesAsync();

        // Assert
        (await db.UserShopItems.CountAsync(x => x.UserId == 1)).Should().Be(1);
    }

    [Fact]
    public async Task GrantDefaultsAsync_WhenNoMatchingAvatarItems_DoesNothing()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await ClearShopCatalogAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var service = new UserDefaultShopItemsService(db);

        // Act
        await service.GrantDefaultsAsync(1);
        await db.SaveChangesAsync();

        // Assert
        (await db.UserShopItems.CountAsync(x => x.UserId == 1)).Should().Be(0);
    }
}
