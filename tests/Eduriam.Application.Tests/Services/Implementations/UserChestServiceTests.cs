using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class UserChestServiceTests
{
    [Fact]
    public async Task OpenAsync_WhenHappyPath_SetsOpenedAt_AndCreditsBalance()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 42, openedAt: null, doubledAt: null);
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        await service.OpenAsync(userChestId);

        // Assert
        var chest = await db.UserChests.SingleAsync(x => x.Id == userChestId);
        chest.OpenedAt.Should().NotBeNull();
        var user = await db.Users.SingleAsync(u => u.Id == userId);
        user.Balance.Should().Be(42m);
    }

    [Fact]
    public async Task OpenAsync_WhenOwnedChestButUserRowMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 10, openedAt: null, doubledAt: null);
        db.Users.Remove(await db.Users.SingleAsync(u => u.Id == userId));
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        var act = () => service.OpenAsync(userChestId);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.StudySessions.UserChestNotFound);
    }

    [Fact]
    public async Task OpenAsync_WhenChestBelongsToOtherUser_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId: 2, value: 10, openedAt: null, doubledAt: null);

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var service = new UserChestService(db, userContext);

        // Act
        var act = () => service.OpenAsync(userChestId);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.StudySessions.UserChestNotFound);
    }

    [Fact]
    public async Task OpenAsync_WhenChestMissingOrNotOwned_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        await SeedUserWithChestAsync(db, userId, value: 10, openedAt: null, doubledAt: null);
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        var act = () => service.OpenAsync(99999);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.StudySessions.UserChestNotFound);
    }

    [Fact]
    public async Task OpenAsync_WhenAlreadyOpened_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 5, openedAt: DateTime.UtcNow.AddHours(-1), doubledAt: null);
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        var act = () => service.OpenAsync(userChestId);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.StudySessions.ChestAlreadyOpened);
    }

    [Fact]
    public async Task OpenAsync_WhenOpened_BalanceDoesNotChangeOnAdditionalSaveChanges()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 10, openedAt: null, doubledAt: null);

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        await service.OpenAsync(userChestId);
        var balanceAfterOpen = (await db.Users.SingleAsync(u => u.Id == userId)).Balance;
        await db.SaveChangesAsync();

        // Assert
        (await db.Users.SingleAsync(u => u.Id == userId)).Balance.Should().Be(balanceAfterOpen);
    }

    [Fact]
    public async Task DoubleAsync_WhenHappyPath_SetsDoubledAt_AndCreditsBalanceAgain()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var opened = DateTime.UtcNow.AddMinutes(-5);
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 20, openedAt: opened, doubledAt: null);
        var user = await db.Users.SingleAsync(u => u.Id == userId);
        user.Balance = 100m;
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        await service.DoubleAsync(userChestId);

        // Assert
        var chest = await db.UserChests.SingleAsync(x => x.Id == userChestId);
        chest.DoubledAt.Should().NotBeNull();
        (await db.Users.SingleAsync(u => u.Id == userId)).Balance.Should().Be(120m);
    }

    [Fact]
    public async Task DoubleAsync_WhenOwnedChestButUserRowMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 10, openedAt: DateTime.UtcNow.AddHours(-1), doubledAt: null);
        db.Users.Remove(await db.Users.SingleAsync(u => u.Id == userId));
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        var act = () => service.DoubleAsync(userChestId);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.StudySessions.UserChestNotFound);
    }

    [Fact]
    public async Task DoubleAsync_WhenNotOpenedYet_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 10, openedAt: null, doubledAt: null);
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        var act = () => service.DoubleAsync(userChestId);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.StudySessions.ChestMustBeOpenedBeforeDoubling);
    }

    [Fact]
    public async Task DoubleAsync_WhenAlreadyDoubled_ThrowsHandledException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        var (userChestId, _) = await SeedUserWithChestAsync(db, userId, value: 10, openedAt: DateTime.UtcNow.AddHours(-1),
            doubledAt: DateTime.UtcNow.AddMinutes(-30));
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var service = new UserChestService(db, userContext);

        // Act
        var act = () => service.DoubleAsync(userChestId);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.StudySessions.ChestRewardAlreadyDoubled);
    }

    private static async Task<(int UserChestId, int LessonId)> SeedUserWithChestAsync(TestAppDbContext db, int userId, int value,
        DateTime? openedAt, DateTime? doubledAt)
    {
        var course = new Product
        {
            Type = ProductType.Course,
            Name = "C",
            Description = "D",
            ThumbnailUrl = "https://example.com/t.png",
            LogoId = "logo"
        };
        db.Products.Add(course);
        await db.SaveChangesAsync();

        var chapter = new Chapter { Name = "Ch", Order = 0, CourseId = course.Id, Product = course };
        db.Chapters.Add(chapter);
        await db.SaveChangesAsync();

        var section = new Section { Name = "Sec", Order = 0, ChapterId = chapter.Id, Chapter = chapter };
        db.Sections.Add(section);
        await db.SaveChangesAsync();

        var lesson = new Lesson
        {
            Name = "L",
            Description = null,
            ThumbnailUrl = "https://example.com/l.png",
            Order = 0,
            SectionId = section.Id,
            Section = section
        };
        db.Lessons.Add(lesson);
        await db.SaveChangesAsync();

        var chest = new Chest { Name = "Test chest", MinValue = 1, MaxValue = 5 };
        db.Chests.Add(chest);
        await db.SaveChangesAsync();

        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com", Balance = 0m });
        await db.SaveChangesAsync();

        var userChest = new UserChest
        {
            UserId = userId,
            ChestId = chest.Id,
            LessonId = lesson.Id,
            Value = value,
            AwardedAt = DateTime.UtcNow.AddDays(-1),
            OpenedAt = openedAt,
            DoubledAt = doubledAt,
            User = await db.Users.SingleAsync(u => u.Id == userId),
            Chest = chest,
            Lesson = lesson
        };
        db.UserChests.Add(userChest);
        await db.SaveChangesAsync();

        return (userChest.Id, lesson.Id);
    }
}
