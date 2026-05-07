using System.Text.Json;
using Eduriam.Application.Models.Feed;
using Eduriam.Application.Models.Notices;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class FeedNoticePublisherServiceTests
{
    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_WhenActorHasNoFollowers_DoesNotAddFeedItem()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.Add(new User { Id = 1, Name = "a", UserName = "a", Email = "a@e.com" });
        await db.SaveChangesAsync();
        var service = new FeedNoticePublisherService(db);
        var publishedAt = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(1, NoticeType.StreakMilestone, new StreakMilestoneNoticeModel { StreakDays = 10 }, publishedAt);
        await db.SaveChangesAsync();

        // Assert
        (await db.FeedItems.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_WhenUnmappedNoticeType_DoesNotAddFeedItem()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await SeedFollowerForActorAsync(db, actorUserId: 1, followerUserId: 2);
        var service = new FeedNoticePublisherService(db);

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(1, NoticeType.ChestReward, new ChestRewardNoticeModel { UserChestId = 1, LessonId = 1, ChestId = 1, Reward = 5 },
            DateTime.UtcNow);
        await db.SaveChangesAsync();

        // Assert
        (await db.FeedItems.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_WhenAchievementIdZero_DoesNotAddFeedItem()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await SeedFollowerForActorAsync(db, actorUserId: 1, followerUserId: 2);
        var service = new FeedNoticePublisherService(db);

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(1, NoticeType.AchievementEarned,
            new AchievementEarnedNoticeModel { AchievementId = 0, Title = "t", Description = "d", BadgeIconName = "" }, DateTime.UtcNow);
        await db.SaveChangesAsync();

        // Assert
        (await db.FeedItems.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_WhenCourseCompletedNameEmpty_DoesNotAddFeedItem()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await SeedFollowerForActorAsync(db, actorUserId: 1, followerUserId: 2);
        var service = new FeedNoticePublisherService(db);

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(1, NoticeType.CourseCompleted, new CourseCompletedNoticeModel { ProductName = "   " },
            DateTime.UtcNow);
        await db.SaveChangesAsync();

        // Assert
        (await db.FeedItems.CountAsync()).Should().Be(0);
    }

    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_StreakMilestone_AddsFeedItemWithPayload()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await SeedFollowerForActorAsync(db, actorUserId: 10, followerUserId: 11);
        var service = new FeedNoticePublisherService(db);
        var publishedAt = new DateTime(2026, 6, 1, 10, 0, 0, DateTimeKind.Utc);

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(10, NoticeType.StreakMilestone, new StreakMilestoneNoticeModel { StreakDays = 50 }, publishedAt);
        await db.SaveChangesAsync();

        // Assert
        var item = await db.FeedItems.SingleAsync();
        item.ActorUserId.Should().Be(10);
        item.MessageType.Should().Be(FeedMessageType.StreakMilestone);
        item.PublishedAt.Should().Be(publishedAt);
        var payload = JsonSerializer.Deserialize<StreakMilestoneFeedPayload>(item.PayloadJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        payload!.Streak.Should().Be(50);
    }

    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_AchievementEarned_AddsFeedItemWithPayload()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await SeedFollowerForActorAsync(db, actorUserId: 3, followerUserId: 4);
        var service = new FeedNoticePublisherService(db);
        var publishedAt = DateTime.UtcNow;

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(3, NoticeType.AchievementEarned,
            new AchievementEarnedNoticeModel { AchievementId = 7, Title = "t", Description = "d", BadgeIconName = "" }, publishedAt);
        await db.SaveChangesAsync();

        // Assert
        var item = await db.FeedItems.SingleAsync();
        item.MessageType.Should().Be(FeedMessageType.AchievementEarned);
        var payload = JsonSerializer.Deserialize<AchievementEarnedFeedPayload>(item.PayloadJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        payload!.AchievementId.Should().Be(7);
    }

    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_LeaguePromoted_AddsFeedItemWithPayload()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await SeedFollowerForActorAsync(db, actorUserId: 5, followerUserId: 6);
        var service = new FeedNoticePublisherService(db);

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(5, NoticeType.LeaguePromoted, new LeaguePromotedNoticeModel { League = LeagueType.Silver },
            DateTime.UtcNow);
        await db.SaveChangesAsync();

        // Assert
        var item = await db.FeedItems.SingleAsync();
        item.MessageType.Should().Be(FeedMessageType.LeaguePromoted);
        var payload = JsonSerializer.Deserialize<LeaguePromotedFeedPayload>(item.PayloadJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        payload!.League.Should().Be(LeagueType.Silver);
    }

    [Fact]
    public async Task TryPublishFeedItemFromNoticeAsync_CourseCompleted_AddsFeedItemWithPayload()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        await SeedFollowerForActorAsync(db, actorUserId: 7, followerUserId: 8);
        var service = new FeedNoticePublisherService(db);

        // Act
        await service.TryPublishFeedItemFromNoticeAsync(7, NoticeType.CourseCompleted, new CourseCompletedNoticeModel { ProductName = "Algebra" },
            DateTime.UtcNow);
        await db.SaveChangesAsync();

        // Assert
        var item = await db.FeedItems.SingleAsync();
        item.MessageType.Should().Be(FeedMessageType.CourseCompleted);
        var payload = JsonSerializer.Deserialize<CourseCompletedFeedPayload>(item.PayloadJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        payload!.ProductName.Should().Be("Algebra");
    }

    private static async Task SeedFollowerForActorAsync(TestAppDbContext db, int actorUserId, int followerUserId)
    {
        db.Users.AddRange(
            new User { Id = actorUserId, Name = "a", UserName = $"u{actorUserId}", Email = $"a{actorUserId}@e.com" },
            new User { Id = followerUserId, Name = "f", UserName = $"u{followerUserId}", Email = $"f{followerUserId}@e.com" });
        await db.SaveChangesAsync();
        db.Following.Add(new UserFollow { FollowerId = followerUserId, FolloweeId = actorUserId });
        await db.SaveChangesAsync();
    }
}
