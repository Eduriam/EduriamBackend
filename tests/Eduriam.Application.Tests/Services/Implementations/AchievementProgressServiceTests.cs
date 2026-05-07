using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class AchievementProgressServiceTests
{
    [Fact]
    public async Task AddLessonCompletionsAsync_WhenDeltaNonPositive_ReturnsEmpty_AndDoesNotCreateUserAchievement()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        _ = await AddLessonAchievementAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var service = new AchievementProgressService(db);

        // Act
        var n0 = await service.AddLessonCompletionsAsync(1, 0);
        var nNeg = await service.AddLessonCompletionsAsync(1, -3);

        // Assert
        n0.Should().BeEmpty();
        nNeg.Should().BeEmpty();
        (await db.UserAchievements.AnyAsync(x => x.UserId == 1)).Should().BeFalse();
    }

    [Fact]
    public async Task AddLessonCompletionsAsync_WhenCrossingFirstLevel_ReturnsNotification_AndSetsHighestLevel()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var firstLevelId = await AddLessonAchievementAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var service = new AchievementProgressService(db);

        // Act
        var notifications = await service.AddLessonCompletionsAsync(1, 10);
        await db.SaveChangesAsync();

        // Assert
        notifications.Should().ContainSingle();
        var ua = await db.UserAchievements.SingleAsync(x => x.UserId == 1);
        ua.CurrentValue.Should().Be(10);
        ua.HighestAchievementLevelId.Should().Be(firstLevelId);
        ua.AchievedAt.Should().NotBeNull();
    }

    [Fact]
    public async Task AddLessonCompletionsAsync_WhenSameHighestLevel_ReturnsNoNotifications()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        _ = await AddLessonAchievementAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var service = new AchievementProgressService(db);
        await service.AddLessonCompletionsAsync(1, 10);
        await db.SaveChangesAsync();

        // Act
        var second = await service.AddLessonCompletionsAsync(1, 5);
        await db.SaveChangesAsync();

        // Assert
        second.Should().BeEmpty();
        (await db.UserAchievements.SingleAsync(x => x.UserId == 1)).CurrentValue.Should().Be(15);
    }

    [Fact]
    public async Task SyncStreakDaysAsync_WhenUserMissing_ReturnsEmpty()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var service = new AchievementProgressService(db);

        // Act
        var result = await service.SyncStreakDaysAsync(404);

        // Assert
        result.Should().BeEmpty();
    }

    [Fact]
    public async Task SyncStreakDaysAsync_WhenStreakCrossesLevel_ReturnsNotification()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var levelId = await AddStreakAchievementAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", Streak = 3 });
        await db.SaveChangesAsync();
        var service = new AchievementProgressService(db);

        // Act
        var notifications = await service.SyncStreakDaysAsync(1);
        await db.SaveChangesAsync();

        // Assert
        notifications.Should().ContainSingle();
        var ua = await db.UserAchievements.SingleAsync(x => x.UserId == 1);
        ua.CurrentValue.Should().Be(3);
        ua.HighestAchievementLevelId.Should().Be(levelId);
    }

    [Fact]
    public async Task SyncLeagueTierAsync_WhenCurrentLeagueNull_UsesMinusOne_AndReturnsNoNotifications()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        _ = await AddLeagueTierAchievementAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = null });
        await db.SaveChangesAsync();
        var service = new AchievementProgressService(db);

        // Act
        var notifications = await service.SyncLeagueTierAsync(1);
        await db.SaveChangesAsync();

        // Assert
        notifications.Should().BeEmpty();
        var ua = await db.UserAchievements.SingleAsync(x => x.UserId == 1);
        ua.CurrentValue.Should().Be(-1);
        ua.HighestAchievementLevelId.Should().BeNull();
    }

    [Fact]
    public async Task SyncLeagueTierAsync_WhenBronze_ReturnsNotification()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await AchievementTestDbCleanup.ClearAchievementDataAsync(db);
        var bronzeLevelId = await AddLeagueTierAchievementAsync(db);
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com", CurrentLeague = LeagueType.Bronze });
        await db.SaveChangesAsync();
        var service = new AchievementProgressService(db);

        // Act
        var notifications = await service.SyncLeagueTierAsync(1);
        await db.SaveChangesAsync();

        // Assert
        notifications.Should().ContainSingle();
        var ua = await db.UserAchievements.SingleAsync(x => x.UserId == 1);
        ua.CurrentValue.Should().Be(1);
        ua.HighestAchievementLevelId.Should().Be(bronzeLevelId);
    }

    private static async Task<int> AddLessonAchievementAsync(TestAppDbContext db)
    {
        var achievement = new Achievement { Name = "Lesson", Description = "d", Type = AchievementType.LessonCompletions };
        achievement.Levels.Add(new AchievementLevel { Goal = 10, LevelOrder = 1 });
        achievement.Levels.Add(new AchievementLevel { Goal = 25, LevelOrder = 2 });
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        var first = achievement.Levels.OrderBy(l => l.LevelOrder).First();
        return first.Id;
    }

    private static async Task<int> AddStreakAchievementAsync(TestAppDbContext db)
    {
        var achievement = new Achievement { Name = "Streak", Description = "d", Type = AchievementType.StreakDays };
        achievement.Levels.Add(new AchievementLevel { Goal = 3, LevelOrder = 1 });
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        return achievement.Levels.Single().Id;
    }

    private static async Task<int> AddLeagueTierAchievementAsync(TestAppDbContext db)
    {
        var achievement = new Achievement { Name = "League", Description = "d", Type = AchievementType.LeagueTier };
        achievement.Levels.Add(new AchievementLevel { Goal = (int)LeagueType.Iron, LevelOrder = 1 });
        achievement.Levels.Add(new AchievementLevel { Goal = (int)LeagueType.Bronze, LevelOrder = 2 });
        db.Achievements.Add(achievement);
        await db.SaveChangesAsync();
        return achievement.Levels.OrderBy(l => l.LevelOrder).Last().Id;
    }
}
