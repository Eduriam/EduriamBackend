using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class ShopServiceTests
{
    private const string ValidIllustrationImageJson = """{"id":"x","kind":0,"illustration":{"kind":0}}""";

    [Fact]
    public async Task GetItemsAsync_WhenRequiredAchievementNotUnlocked_SetsIsLocked_AndZeroAvailable()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        db.Users.Add(new User
        {
            Id = userId,
            Name = "n",
            UserName = "u",
            Email = "e@example.com",
            Balance = 1000m
        });
        db.ShopItems.Add(new ShopItem
        {
            Id = 9001,
            Name = "Gated",
            Price = 50m,
            Type = ShopItemType.StreakFreeze,
            ImageJson = ValidIllustrationImageJson,
            RequiredAchievementId = 1,
            MaxPurchasesPerUser = 1
        });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var items = await service.GetItemsAsync();

        // Assert
        var gated = items.Should().ContainSingle(x => x.Id == 9001).Subject;
        gated.IsLocked.Should().BeTrue();
        gated.AvailableToPurchase.Should().Be(0);
        gated.RemainingCount.Should().Be(0);
    }

    [Fact]
    public async Task GetItemsAsync_WhenAchievementUnlocked_IsNotLocked_AndAvailableReflectsPurchaseCount()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com", Balance = 1000m });
        db.UserAchievements.Add(new UserAchievement
        {
            UserId = userId,
            AchievementId = 1,
            CurrentValue = 10,
            HighestAchievementLevelId = 1
        });
        db.ShopItems.Add(new ShopItem
        {
            Id = 9002,
            Name = "Gated ok",
            Price = 10m,
            Type = ShopItemType.StreakFreeze,
            ImageJson = ValidIllustrationImageJson,
            RequiredAchievementId = 1,
            MaxPurchasesPerUser = 3
        });
        db.UserShopItems.Add(new UserShopItem
        {
            UserId = userId,
            ShopItemId = 9002,
            PurchasedAt = DateTime.UtcNow.AddDays(-1)
        });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var items = await service.GetItemsAsync();

        // Assert
        var gated = items.Should().ContainSingle(x => x.Id == 9002).Subject;
        gated.IsLocked.Should().BeFalse();
        gated.MaxPurchasesPerUser.Should().Be(3);
        gated.AvailableToPurchase.Should().Be(2);
    }

    [Fact]
    public async Task PurchaseAsync_WhenHappyPath_DebitsBalance_AndAddsUserShopItem()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        const int shopItemId = 81001;
        db.ShopItems.Add(new ShopItem
        {
            Id = shopItemId,
            Name = "Buyable",
            Price = 100m,
            Type = ShopItemType.StreakFreeze,
            ImageJson = ValidIllustrationImageJson,
            RequiredAchievementId = null,
            MaxPurchasesPerUser = 5
        });
        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com", Balance = 500m });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        await service.PurchaseAsync(shopItemId);

        // Assert
        var user = await db.Users.SingleAsync(u => u.Id == userId);
        user.Balance.Should().Be(400m);
        var rows = await db.UserShopItems.Where(x => x.UserId == userId && x.ShopItemId == shopItemId).ToListAsync();
        rows.Should().ContainSingle();
    }

    [Fact]
    public async Task PurchaseAsync_WhenUserMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(99);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var act = () => service.PurchaseAsync(81001);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.UserNotFound);
    }

    [Fact]
    public async Task PurchaseAsync_WhenShopItemMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var act = () => service.PurchaseAsync(999999);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Shop.ShopItemNotFound);
    }

    [Fact]
    public async Task PurchaseAsync_WhenAchievementGateFails_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", Balance = 1000m });
        db.ShopItems.Add(new ShopItem
        {
            Id = 9003,
            Name = "Locked buy",
            Price = 1m,
            Type = ShopItemType.StreakFreeze,
            ImageJson = ValidIllustrationImageJson,
            RequiredAchievementId = 1,
            MaxPurchasesPerUser = 1
        });
        await db.SaveChangesAsync();
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var act = () => service.PurchaseAsync(9003);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Shop.ShopItemNotUnlocked);
    }

    [Fact]
    public async Task PurchaseAsync_WhenPurchaseLimitReached_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        const int shopItemId = 81002;
        db.ShopItems.Add(new ShopItem
        {
            Id = shopItemId,
            Name = "Limited",
            Price = 1m,
            Type = ShopItemType.StreakFreeze,
            ImageJson = ValidIllustrationImageJson,
            RequiredAchievementId = null,
            MaxPurchasesPerUser = 2
        });
        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com", Balance = 1000m });
        db.UserShopItems.AddRange(
            new UserShopItem { UserId = userId, ShopItemId = shopItemId, PurchasedAt = DateTime.UtcNow.AddDays(-2) },
            new UserShopItem { UserId = userId, ShopItemId = shopItemId, PurchasedAt = DateTime.UtcNow.AddDays(-1) });
        await db.SaveChangesAsync();
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var act = () => service.PurchaseAsync(shopItemId);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Shop.PurchaseLimitReached);
    }

    [Fact]
    public async Task PurchaseAsync_WhenInsufficientBalance_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int shopItemId = 81003;
        db.ShopItems.Add(new ShopItem
        {
            Id = shopItemId,
            Name = "Pricey",
            Price = 100m,
            Type = ShopItemType.StreakFreeze,
            ImageJson = ValidIllustrationImageJson,
            RequiredAchievementId = null,
            MaxPurchasesPerUser = 5
        });
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", Balance = 50m });
        await db.SaveChangesAsync();
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var act = () => service.PurchaseAsync(shopItemId);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Shop.InsufficientBalance);
    }

    [Fact]
    public async Task GetMyShopItemsAsync_OrdersByPurchasedAtDescending_ThenById()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        db.ShopItems.AddRange(
            new ShopItem
            {
                Id = 81101,
                Name = "A",
                Price = 0m,
                Type = ShopItemType.StreakFreeze,
                ImageJson = ValidIllustrationImageJson,
                MaxPurchasesPerUser = 10
            },
            new ShopItem
            {
                Id = 81102,
                Name = "B",
                Price = 0m,
                Type = ShopItemType.StreakFreeze,
                ImageJson = ValidIllustrationImageJson,
                MaxPurchasesPerUser = 10
            },
            new ShopItem
            {
                Id = 81103,
                Name = "C",
                Price = 0m,
                Type = ShopItemType.StreakFreeze,
                ImageJson = ValidIllustrationImageJson,
                MaxPurchasesPerUser = 10
            });
        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com" });
        var oldest = new DateTime(2026, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        var middle = new DateTime(2026, 2, 1, 12, 0, 0, DateTimeKind.Utc);
        var newest = new DateTime(2026, 3, 1, 12, 0, 0, DateTimeKind.Utc);
        db.UserShopItems.AddRange(
            new UserShopItem { UserId = userId, ShopItemId = 81101, PurchasedAt = oldest },
            new UserShopItem { UserId = userId, ShopItemId = 81102, PurchasedAt = middle },
            new UserShopItem { UserId = userId, ShopItemId = 81103, PurchasedAt = newest });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new ShopService(db, userContext, new ShopMapper());

        // Act
        var mine = await service.GetMyShopItemsAsync();

        // Assert
        mine.Should().HaveCount(3);
        mine[0].ShopItemId.Should().Be(81103);
        mine[1].ShopItemId.Should().Be(81102);
        mine[2].ShopItemId.Should().Be(81101);
    }
}
