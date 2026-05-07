using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class AchievementServiceTests
{
    [Fact]
    public async Task GetMyAchievementsAsync_ReturnsOneRowPerAchievement_AndMapsUserProgressWhenPresent()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var achievement = new Achievement { Name = "A1", Description = "D1", Type = AchievementType.LessonCompletions };
        achievement.Levels.Add(new AchievementLevel { Goal = 5, LevelOrder = 1 });
        achievement.Levels.Add(new AchievementLevel { Goal = 10, LevelOrder = 2 });
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        var level1 = achievement.Levels.OrderBy(l => l.LevelOrder).First();

        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        db.UserAchievements.Add(new UserAchievement
        {
            UserId = 1,
            AchievementId = achievement.Id,
            CurrentValue = 3,
            HighestAchievementLevelId = level1.Id
        });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var notices = Substitute.For<INoticeService>();
        var service = new AchievementService(db, userContext, new AchievementMapper(), notices);

        // Act
        var list = await service.GetMyAchievementsAsync();

        // Assert
        list.Should().ContainSingle();
        var row = list[0];
        row.AchievementId.Should().Be(achievement.Id);
        row.Type.Should().Be(AchievementType.LessonCompletions);
        row.UserAchievementId.Should().NotBeNull();
        row.CurrentLevel.Should().Be(1);
    }

    [Fact]
    public async Task GetMyAchievementsAsync_WhenNoUserProgress_ReturnsRowsWithNullUserAchievementId()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var achievement = new Achievement { Name = "A2", Description = "D2", Type = AchievementType.ReviewCompletions };
        achievement.Levels.Add(new AchievementLevel { Goal = 1, LevelOrder = 1 });
        db.Achievements.Add(achievement);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var notices = Substitute.For<INoticeService>();
        var service = new AchievementService(db, userContext, new AchievementMapper(), notices);

        // Act
        var list = await service.GetMyAchievementsAsync();

        // Assert
        list.Should().ContainSingle();
        list[0].UserAchievementId.Should().BeNull();
        list[0].CurrentLevel.Should().Be(0);
    }

    [Fact]
    public async Task UnlockAchievementAsync_WhenAchievementTypeMissing_ThrowsNotFoundException()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var notices = Substitute.For<INoticeService>();
        var service = new AchievementService(db, userContext, new AchievementMapper(), notices);

        // Act
        var act = () => service.UnlockAchievementAsync(AchievementType.LessonCompletions);

        // Assert
        var ex = await act.Should().ThrowAsync<NotFoundException>();
        ex.Which.Code.Should().Be(ErrorCodes.Shop.AchievementNotFound);
    }

    [Fact]
    public async Task UnlockAchievementAsync_WhenAlreadyAtMax_DoesNotNotify_AndDoesNotChangeRow()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var achievement = new Achievement { Name = "Max", Description = "D", Type = AchievementType.FeedReactions };
        achievement.Levels.Add(new AchievementLevel { Goal = 1, LevelOrder = 1 });
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        var maxLevel = achievement.Levels.Single();
        var achievedAt = new DateTime(2025, 6, 1, 0, 0, 0, DateTimeKind.Utc);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        db.UserAchievements.Add(new UserAchievement
        {
            UserId = 1,
            AchievementId = achievement.Id,
            CurrentValue = maxLevel.Goal,
            HighestAchievementLevelId = maxLevel.Id,
            AchievedAt = achievedAt
        });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var notices = Substitute.For<INoticeService>();
        var service = new AchievementService(db, userContext, new AchievementMapper(), notices);

        // Act
        await service.UnlockAchievementAsync(AchievementType.FeedReactions);

        // Assert
        await notices.DidNotReceive().TryAddAchievementEarnedNoticeAsync(Arg.Any<int>(), Arg.Any<int>(), Arg.Any<string>(), Arg.Any<string>(), Arg.Any<string>());
        var ua = await db.UserAchievements.SingleAsync(x => x.UserId == 1 && x.AchievementId == achievement.Id);
        ua.AchievedAt.Should().Be(achievedAt);
    }

    [Fact]
    public async Task UnlockAchievementAsync_WhenNoExistingRow_CreatesAtMax_AndNotifies()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var achievement = new Achievement { Name = "New", Description = "Desc", Type = AchievementType.CourseCompletions };
        achievement.Levels.Add(new AchievementLevel { Goal = 5, LevelOrder = 1 });
        achievement.Levels.Add(new AchievementLevel { Goal = 10, LevelOrder = 2 });
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        var maxLevel = achievement.Levels.OrderByDescending(l => l.LevelOrder).First();

        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var notices = Substitute.For<INoticeService>();
        var service = new AchievementService(db, userContext, new AchievementMapper(), notices);

        // Act
        await service.UnlockAchievementAsync(AchievementType.CourseCompletions);

        // Assert
        await notices.Received(1).TryAddAchievementEarnedNoticeAsync(1, achievement.Id, achievement.Name, achievement.Description, string.Empty);
        var ua = await db.UserAchievements.SingleAsync(x => x.UserId == 1 && x.AchievementId == achievement.Id);
        ua.CurrentValue.Should().Be(maxLevel.Goal);
        ua.HighestAchievementLevelId.Should().Be(maxLevel.Id);
        ua.AchievedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task UnlockAchievementAsync_WhenExistingBelowMax_UpdatesToMax_AndNotifies()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var achievement = new Achievement { Name = "Up", Description = "D", Type = AchievementType.PerfectLessonCompletions };
        achievement.Levels.Add(new AchievementLevel { Goal = 1, LevelOrder = 1 });
        achievement.Levels.Add(new AchievementLevel { Goal = 100, LevelOrder = 2 });
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        var maxLevel = achievement.Levels.OrderByDescending(l => l.LevelOrder).First();
        var lowLevel = achievement.Levels.OrderBy(l => l.LevelOrder).First();

        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        db.UserAchievements.Add(new UserAchievement
        {
            UserId = 1,
            AchievementId = achievement.Id,
            CurrentValue = 1,
            HighestAchievementLevelId = lowLevel.Id,
            AchievedAt = DateTime.UtcNow.AddDays(-2)
        });
        await db.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);
        var notices = Substitute.For<INoticeService>();
        var service = new AchievementService(db, userContext, new AchievementMapper(), notices);

        // Act
        await service.UnlockAchievementAsync(AchievementType.PerfectLessonCompletions);

        // Assert
        await notices.Received(1).TryAddAchievementEarnedNoticeAsync(1, achievement.Id, achievement.Name, achievement.Description, string.Empty);
        var ua = await db.UserAchievements.SingleAsync(x => x.UserId == 1);
        ua.CurrentValue.Should().Be(maxLevel.Goal);
        ua.HighestAchievementLevelId.Should().Be(maxLevel.Id);
    }
}
