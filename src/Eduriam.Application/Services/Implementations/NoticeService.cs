using System.Text.Json;
using System.Text.Json.Serialization;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Notices;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Stripe;

namespace Eduriam.Application.Services.Implementations;

public class NoticeService(AppDbContext dbContext, ICurrentUserContext userContext, NoticeMapper noticeMapper,
    IFeedNoticePublisher feedNoticePublisher, IOptions<NoticeOptions> noticeOptions, IOptions<SubscriptionOptions> subscriptionOptions)
    : INoticeService
{
    private readonly NoticeOptions _noticeOptions = noticeOptions.Value;
    private readonly SubscriptionOptions _subscriptionOptions = subscriptionOptions.Value;

    private static readonly JsonSerializerOptions PayloadJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public async Task<PagedResult<NoticeModel>> GetMyNoticesAsync(PaginationFilter filter)
    {
        var userId = userContext.UserId;
        await EnsureFreeTrialMarketingNoticesAsync(userId);
        await EnsureFreeTrialEndNoticesAsync(userId);
        var now = DateTime.UtcNow;

        var query = dbContext.UserNotices
            .AsNoTracking()
            .Where(n => n.UserId == userId && n.ActiveFrom <= now)
            .OrderByDescending(n => n.CreatedAt);

        var paged = await query.ToPagedResultAsync(filter);
        var items = paged.Items.Select(noticeMapper.ToNoticeModel).ToList();
        return new PagedResult<NoticeModel>(items, paged.TotalItems, paged.Page, paged.PageSize);
    }

    public async Task DismissNoticeAsync(int noticeId)
    {
        var userId = userContext.UserId;
        var rows = await dbContext.UserNotices
            .Where(n => n.Id == noticeId && n.UserId == userId)
            .ToListAsync();
        if (rows.Count == 0)
            return;

        dbContext.UserNotices.RemoveRange(rows);
        await dbContext.SaveChangesAsync();
    }

    public Task TryAddChestRewardNoticeAsync(int userId, int userChestId, int lessonId, int chestId, string chestName, int reward)
    {
        var payload = new ChestRewardNoticeModel
        {
            UserChestId = userChestId,
            LessonId = lessonId,
            ChestId = chestId,
            ChestName = chestName,
            Reward = reward,
        };
        return TryAddNoticeAsync(userId, NoticeType.ChestReward, payload);
    }

    public async Task TryAddAchievementEarnedNoticeAsync(int userId, int achievementId, string title, string description, string badgeIconName)
    {
        var achievementType = await dbContext.Achievements
            .AsNoTracking()
            .Where(a => a.Id == achievementId)
            .Select(a => (AchievementType?)a.Type)
            .FirstOrDefaultAsync();

        if (!achievementType.HasValue)
            throw new NotFoundException(ErrorCodes.Shop.AchievementNotFound);

        var payload = new AchievementEarnedNoticeModel
        {
            AchievementId = achievementId,
            AchievementType = achievementType.Value,
            Title = title,
            Description = description,
            BadgeIconName = badgeIconName,
        };
        await TryAddNoticeAsync(userId, NoticeType.AchievementEarned, payload);
    }

    public Task TryAddStreakMilestoneNoticeAsync(int userId, int streakDays)
    {
        var payload = new StreakMilestoneNoticeModel { StreakDays = streakDays };
        return TryAddNoticeAsync(userId, NoticeType.StreakMilestone, payload);
    }

    public Task TryAddStreakLostNoticeAsync(int userId, int previousStreakDays)
    {
        var payload = new StreakLostNoticeModel { PreviousStreakDays = previousStreakDays };
        return TryAddNoticeAsync(userId, NoticeType.StreakLost, payload);
    }

    public Task TryAddStreakSavedNoticeAsync(int userId, int streakDays, int freezesLeft)
    {
        var payload = new StreakSavedNoticeModel { StreakDays = streakDays, FreezesLeft = freezesLeft };
        return TryAddNoticeAsync(userId, NoticeType.StreakSaved, payload);
    }

    public Task TryAddLeaguePromotedNoticeAsync(int userId, LeagueType league)
    {
        var payload = new LeaguePromotedNoticeModel { League = league };
        return TryAddNoticeAsync(userId, NoticeType.LeaguePromoted, payload);
    }

    public Task TryAddLeagueDemotedNoticeAsync(int userId, LeagueType league)
    {
        var payload = new LeagueDemotedNoticeModel { League = league };
        return TryAddNoticeAsync(userId, NoticeType.LeagueDemoted, payload);
    }

    public Task TryAddCourseCompletedNoticeAsync(int userId, string productName)
    {
        var payload = new CourseCompletedNoticeModel { ProductName = productName };
        return TryAddNoticeAsync(userId, NoticeType.CourseCompleted, payload);
    }

    private async Task EnsureFreeTrialMarketingNoticesAsync(int userId)
    {
        if (await dbContext.Subscriptions.AnyAsync(s => s.UserId == userId))
            return;

        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var now = DateTime.UtcNow;
        var interval = TimeSpan.FromDays(_noticeOptions.FreeTrialIntervalDays);
        if (user.LastFreeTrialOfferAt is DateTime last && now - last < interval)
            return;

        user.LastFreeTrialOfferAt = now;
        var json = JsonSerializer.Serialize(new FreeTrialNoticeModel(), PayloadJsonOptions);
        dbContext.UserNotices.Add(new UserNotice
        {
            UserId = userId,
            Type = NoticeType.FreeTrial,
            PayloadJson = json,
            CreatedAt = now,
            ActiveFrom = now.AddMinutes(_noticeOptions.FreeTrialActivationDelayMinutes),
        });

        await dbContext.SaveChangesAsync();
    }

    private async Task EnsureFreeTrialEndNoticesAsync(int userId)
    {
        if (string.IsNullOrEmpty(_subscriptionOptions.StripeApiKey))
            return;

        var sub = await dbContext.Subscriptions
            .Where(s => s.UserId == userId && s.Status == SubscriptionStatus.Trialing)
            .OrderByDescending(s => s.Id)
            .FirstOrDefaultAsync();

        if (sub is null)
            return;

        StripeConfiguration.ApiKey = _subscriptionOptions.StripeApiKey;
        var stripeSubscriptionService = new Stripe.SubscriptionService();
        Stripe.Subscription stripeSub;

        try
        {
            stripeSub = await stripeSubscriptionService.GetAsync(sub.StripeSubscriptionId);
        }
        catch (StripeException)
        {
            return;
        }

        if (!stripeSub.TrialEnd.HasValue)
            return;

        var trialEnd = stripeSub.TrialEnd.Value;
        var daysLeft = (int)Math.Ceiling((trialEnd - DateTime.UtcNow).TotalDays);
        if (daysLeft < 0)
            return;

        foreach (var d in _noticeOptions.TrialEndNoticeDays)
        {
            if (daysLeft != d)
                continue;

            var payload = new FreeTrialEndNoticeModel { DaysLeft = daysLeft };
            var json = JsonSerializer.Serialize(payload, PayloadJsonOptions);

            if (await dbContext.UserNotices.AnyAsync(n => n.UserId == userId
                    && n.Type == NoticeType.FreeTrialEnd
                    && n.PayloadJson == json))
            {
                continue;
            }

            await TryAddNoticeAsync(userId, NoticeType.FreeTrialEnd, payload);
        }
    }

    private async Task TryAddNoticeAsync<T>(int userId, NoticeType type, T payload) where T : class
    {
        var createdAt = DateTime.UtcNow;
        var json = JsonSerializer.Serialize(payload, PayloadJsonOptions);
        dbContext.UserNotices.Add(new UserNotice
        {
            UserId = userId,
            Type = type,
            PayloadJson = json,
            CreatedAt = createdAt,
            ActiveFrom = createdAt,
        });

        await feedNoticePublisher.TryPublishFeedItemFromNoticeAsync(userId, type, payload, createdAt);
        await dbContext.SaveChangesAsync();
    }
}
