using System.Text.Json;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Notices;
using Eduriam.Application.Options;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class NoticeServiceTests
{
    private static NoticeService CreateNoticeService(TestAppDbContext db, int userId, IFeedNoticePublisher publisher,
        int freeTrialIntervalDays = 30)
    {
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);
        var noticeOptions = Microsoft.Extensions.Options.Options.Create(new NoticeOptions
        {
            FreeTrialIntervalDays = freeTrialIntervalDays,
            FreeTrialActivationDelayMinutes = 0,
            TrialEndNoticeDays = []
        });
        var subscriptionOptions = Microsoft.Extensions.Options.Options.Create(new SubscriptionOptions { StripeApiKey = string.Empty });
        return new NoticeService(db, userContext, new NoticeMapper(), publisher, noticeOptions, subscriptionOptions);
    }

    [Fact]
    public async Task GetMyNoticesAsync_OrdersByCreatedAtDescending_AndFiltersByActiveFrom()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        var userId = 1;
        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com" });
        db.Subscriptions.Add(new Subscription
        {
            UserId = userId,
            StripeCustomerId = "c",
            StripeSubscriptionId = "s",
            Status = SubscriptionStatus.Active
        });
        var now = DateTime.UtcNow;
        db.UserNotices.AddRange(
            new UserNotice
            {
                UserId = userId,
                Type = NoticeType.StreakMilestone,
                PayloadJson = """{"streakDays":1}""",
                CreatedAt = now.AddHours(-2),
                ActiveFrom = now.AddHours(-3)
            },
            new UserNotice
            {
                UserId = userId,
                Type = NoticeType.StreakMilestone,
                PayloadJson = """{"streakDays":2}""",
                CreatedAt = now.AddHours(-1),
                ActiveFrom = now.AddHours(-2)
            },
            new UserNotice
            {
                UserId = userId,
                Type = NoticeType.StreakMilestone,
                PayloadJson = """{"streakDays":3}""",
                CreatedAt = now.AddHours(-3),
                ActiveFrom = now.AddDays(1)
            });
        await db.SaveChangesAsync();

        var publisher = Substitute.For<IFeedNoticePublisher>();
        var service = CreateNoticeService(db, userId, publisher);
        var filter = new PaginationFilter { Page = 1, PageSize = 50 };

        // Act
        var page = await service.GetMyNoticesAsync(filter);

        // Assert
        page.Items.Should().HaveCount(2);
        page.Items[0].CreatedAt!.Value.Should().BeAfter(page.Items[1].CreatedAt!.Value);
    }

    [Fact]
    public async Task GetMyNoticesAsync_WhenEligible_AddsSingleFreeTrialNotice_AndThrottlesSecondCall()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var publisher = Substitute.For<IFeedNoticePublisher>();
        var service = CreateNoticeService(db, userId, publisher, freeTrialIntervalDays: 30);
        var filter = new PaginationFilter { Page = 1, PageSize = 50 };

        // Act
        await service.GetMyNoticesAsync(filter);
        await service.GetMyNoticesAsync(filter);

        // Assert
        (await db.UserNotices.CountAsync(n => n.UserId == userId && n.Type == NoticeType.FreeTrial)).Should().Be(1);
        (await db.Users.SingleAsync(u => u.Id == userId)).LastFreeTrialOfferAt.Should().NotBeNull();
    }

    [Fact]
    public async Task GetMyNoticesAsync_WhenUserHasSubscription_DoesNotAddFreeTrialNotice()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        const int userId = 1;
        db.Users.Add(new User { Id = userId, Name = "n", UserName = "u", Email = "e@example.com" });
        db.Subscriptions.Add(new Subscription
        {
            UserId = userId,
            StripeCustomerId = "c",
            StripeSubscriptionId = "s",
            Status = SubscriptionStatus.Active
        });
        await db.SaveChangesAsync();
        var publisher = Substitute.For<IFeedNoticePublisher>();
        var service = CreateNoticeService(db, userId, publisher);
        var filter = new PaginationFilter { Page = 1, PageSize = 50 };

        // Act
        await service.GetMyNoticesAsync(filter);

        // Assert
        (await db.UserNotices.AnyAsync(n => n.UserId == userId && n.Type == NoticeType.FreeTrial)).Should().BeFalse();
    }

    [Fact]
    public async Task DismissNoticeAsync_DeletesOnlyCurrentUserNotice()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.AddRange(
            new User { Id = 1, Name = "a", UserName = "a", Email = "a@e.com" },
            new User { Id = 2, Name = "b", UserName = "b", Email = "b@e.com" });
        var now = DateTime.UtcNow;
        db.UserNotices.AddRange(
            new UserNotice { UserId = 1, Type = NoticeType.StreakMilestone, PayloadJson = "{}", CreatedAt = now, ActiveFrom = now },
            new UserNotice { UserId = 2, Type = NoticeType.StreakMilestone, PayloadJson = "{}", CreatedAt = now, ActiveFrom = now });
        await db.SaveChangesAsync();
        var notice1Id = (await db.UserNotices.SingleAsync(n => n.UserId == 1)).Id;
        var publisher = Substitute.For<IFeedNoticePublisher>();
        var service = CreateNoticeService(db, 1, publisher);

        // Act
        await service.DismissNoticeAsync(notice1Id);

        // Assert
        (await db.UserNotices.CountAsync()).Should().Be(1);
        (await db.UserNotices.SingleAsync()).UserId.Should().Be(2);
    }

    [Fact]
    public async Task TryAddAchievementEarnedNoticeAsync_PersistsNotice_AndCallsPublisher()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        db.Achievements.Add(new Achievement
        {
            Id = 5,
            Name = "a",
            Description = "d",
            Type = AchievementType.LessonCompletions
        });
        await db.SaveChangesAsync();
        var publisher = Substitute.For<IFeedNoticePublisher>();
        var service = CreateNoticeService(db, 1, publisher);

        // Act
        await service.TryAddAchievementEarnedNoticeAsync(1, 5, "Title", "Desc", "badge");
        await db.SaveChangesAsync();

        // Assert
        await publisher.Received(1).TryPublishFeedItemFromNoticeAsync(
            1,
            NoticeType.AchievementEarned,
            Arg.Is<AchievementEarnedNoticeModel>(m => m.AchievementId == 5 && m.Title == "Title" && m.Description == "Desc" && m.BadgeIconName == "badge"),
            Arg.Any<DateTime>());
        var row = await db.UserNotices.SingleAsync(n => n.UserId == 1 && n.Type == NoticeType.AchievementEarned);
        var payload = JsonSerializer.Deserialize<AchievementEarnedNoticeModel>(row.PayloadJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        payload!.AchievementId.Should().Be(5);
        payload.Title.Should().Be("Title");
    }

    [Fact]
    public async Task TryAddLeaguePromotedNoticeAsync_PersistsLeaguePromotedType()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var publisher = Substitute.For<IFeedNoticePublisher>();
        var service = CreateNoticeService(db, 1, publisher);

        // Act
        await service.TryAddLeaguePromotedNoticeAsync(1, LeagueType.Gold);
        await db.SaveChangesAsync();

        // Assert
        var row = await db.UserNotices.SingleAsync(n => n.UserId == 1 && n.Type == NoticeType.LeaguePromoted);
        var payload = JsonSerializer.Deserialize<LeaguePromotedNoticeModel>(row.PayloadJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        payload!.League.Should().Be(LeagueType.Gold);
    }

    [Fact]
    public async Task TryAddLeagueDemotedNoticeAsync_PersistsLeagueDemotedType()
    {
        // Arrange
        await using var db = TestDbContextFactory.CreateInMemory();
        db.Users.Add(new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" });
        await db.SaveChangesAsync();
        var publisher = Substitute.For<IFeedNoticePublisher>();
        var service = CreateNoticeService(db, 1, publisher);

        // Act
        await service.TryAddLeagueDemotedNoticeAsync(1, LeagueType.Iron);
        await db.SaveChangesAsync();

        // Assert
        var row = await db.UserNotices.SingleAsync(n => n.UserId == 1 && n.Type == NoticeType.LeagueDemoted);
        var payload = JsonSerializer.Deserialize<LeagueDemotedNoticeModel>(row.PayloadJson,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        payload!.League.Should().Be(LeagueType.Iron);
    }
}
