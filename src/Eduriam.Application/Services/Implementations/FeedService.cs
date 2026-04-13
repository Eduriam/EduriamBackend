using System.Text.Json;
using System.Text.Json.Serialization;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Feed;
using Eduriam.Application.Services;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class FeedService(AppDbContext dbContext, ICurrentUserContext userContext, UserMapper userMapper,
    IAchievementProgressService achievementProgressService, INoticeService noticeService) : IFeedService
{
    private const int FeedVisibleDays = 7;

    private static readonly JsonSerializerOptions DeserializeFeedPayloadOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public async Task<PagedResult<FeedItemResponseModel>> GetMyFeedAsync(PaginationFilter filter)
    {
        var viewerId = userContext.UserId;
        var followeeIds = await dbContext.Following
            .AsNoTracking()
            .Where(f => f.FollowerId == viewerId)
            .Select(f => f.FolloweeId)
            .ToListAsync();

        var page = filter.Page <= 0 ? PaginationFilter.DefaultPage : filter.Page;
        var pageSize = filter.PageSize <= 0 ? PaginationFilter.DefaultPageSize : filter.PageSize;

        if (followeeIds.Count == 0)
            return new PagedResult<FeedItemResponseModel>([], 0, page, pageSize);

        var cutoff = DateTime.UtcNow.AddDays(-FeedVisibleDays);
        var query = dbContext.FeedItems
            .AsNoTracking()
            .Where(i => followeeIds.Contains(i.ActorUserId) && i.PublishedAt >= cutoff)
            .Include(i => i.Actor)
            .ThenInclude(a => a.Avatar)
            .Include(i => i.Reactions)
            .OrderByDescending(i => i.PublishedAt);

        var paged = await query.ToPagedResultAsync(filter);

        if (paged.Items.Count == 0)
            return new PagedResult<FeedItemResponseModel>([], paged.TotalItems, paged.Page, paged.PageSize);

        var pageItemIds = paged.Items.Select(i => i.Id).ToList();
        var seenIds = await dbContext.FeedItemSeens
            .AsNoTracking()
            .Where(s => s.ViewerUserId == viewerId && pageItemIds.Contains(s.FeedItemId))
            .Select(s => s.FeedItemId)
            .ToHashSetAsync();

        var models = paged.Items.Select(item => MapToResponse(item, seenIds.Contains(item.Id))).ToList();
        return new PagedResult<FeedItemResponseModel>(models, paged.TotalItems, paged.Page, paged.PageSize);
    }

    public async Task SetReactionAsync(int feedItemId, FeedReactionType reactionType)
    {
        var userId = userContext.UserId;
        await EnsureFeedItemAccessibleAsync(feedItemId, userId);

        var existing = await dbContext.FeedItemReactions
            .FirstOrDefaultAsync(r => r.FeedItemId == feedItemId && r.UserId == userId);

        var now = DateTime.UtcNow;
        if (existing is null)
        {
            dbContext.FeedItemReactions.Add(new FeedItemReaction
            {
                FeedItemId = feedItemId,
                UserId = userId,
                ReactionType = reactionType,
                ReactedAt = now,
            });
            var achievementNotices = await achievementProgressService.AddFeedReactionsAsync(userId, 1);
            await dbContext.SaveChangesAsync();
            foreach (var n in achievementNotices)
                await noticeService.TryAddAchievementEarnedNoticeAsync(userId, n.AchievementId, n.Name, n.Description, string.Empty);
            return;
        }

        existing.ReactionType = reactionType;
        existing.ReactedAt = now;

        await dbContext.SaveChangesAsync();
    }

    public async Task ClearReactionAsync(int feedItemId, FeedReactionType reactionType)
    {
        var userId = userContext.UserId;
        await EnsureFeedItemAccessibleAsync(feedItemId, userId);

        var deleted = await dbContext.FeedItemReactions
            .Where(r => r.FeedItemId == feedItemId && r.UserId == userId && r.ReactionType == reactionType)
            .ExecuteDeleteAsync();
    }

    public async Task MarkSeenAsync(IReadOnlyList<int> feedItemIds)
    {
        if (feedItemIds.Count == 0)
            return;

        var userId = userContext.UserId;
        var distinctIds = feedItemIds.Distinct().ToList();
        var followeeIds = await dbContext.Following
            .AsNoTracking()
            .Where(f => f.FollowerId == userId)
            .Select(f => f.FolloweeId)
            .ToListAsync();

        if (followeeIds.Count == 0)
            return;

        var cutoff = DateTime.UtcNow.AddDays(-FeedVisibleDays);
        var allowedIds = await dbContext.FeedItems
            .AsNoTracking()
            .Where(i => distinctIds.Contains(i.Id) && followeeIds.Contains(i.ActorUserId) && i.PublishedAt >= cutoff)
            .Select(i => i.Id)
            .ToListAsync();

        var alreadySeen = await dbContext.FeedItemSeens
            .Where(s => s.ViewerUserId == userId && allowedIds.Contains(s.FeedItemId))
            .Select(s => s.FeedItemId)
            .ToHashSetAsync();

        foreach (var id in allowedIds.Where(id => !alreadySeen.Contains(id)))
        {
            dbContext.FeedItemSeens.Add(new FeedItemSeen { FeedItemId = id, ViewerUserId = userId });
        }

        await dbContext.SaveChangesAsync();
    }

    private async Task EnsureFeedItemAccessibleAsync(int feedItemId, int viewerId)
    {
        var item = await dbContext.FeedItems.AsNoTracking().FirstOrDefaultAsync(i => i.Id == feedItemId);
        if (item is null)
            throw new NotFoundException(ErrorCodes.Feed.FeedItemNotFound);

        if (item.PublishedAt < DateTime.UtcNow.AddDays(-FeedVisibleDays))
            throw new ForbiddenException(ErrorCodes.Feed.FeedItemForbidden);

        var follows = await dbContext.Following.AnyAsync(f =>
            f.FollowerId == viewerId && f.FolloweeId == item.ActorUserId);
        if (!follows)
            throw new ForbiddenException(ErrorCodes.Feed.FeedItemForbidden);
    }

    private FeedItemResponseModel MapToResponse(FeedItem item, bool seen)
    {
        var model = new FeedItemResponseModel
        {
            Id = item.Id,
            Message = item.MessageType,
            SeenByUser = seen,
            Author = item.Actor.Name,
            Avatar = item.Actor.Avatar is { } actorAvatar
                ? userMapper.ToAvatarModel(actorAvatar)
                : null,
            Reactions = BuildReactionGroups(item.Reactions),
            PublishedAt = item.PublishedAt,
        };
        ApplyPayloadFields(model, item.MessageType, item.PayloadJson);
        return model;
    }

    private static void ApplyPayloadFields(FeedItemResponseModel model, FeedMessageType messageType, string payloadJson)
    {
        switch (messageType)
        {
            case FeedMessageType.StreakMilestone:
                if (JsonSerializer.Deserialize<StreakMilestoneFeedPayload>(payloadJson, DeserializeFeedPayloadOptions) is { } sp)
                    model.Streak = sp.Streak;
                break;
            case FeedMessageType.AchievementEarned:
                if (JsonSerializer.Deserialize<AchievementEarnedFeedPayload>(payloadJson, DeserializeFeedPayloadOptions) is { } ap)
                    model.AchievementId = ap.AchievementId;
                break;
            case FeedMessageType.LeaguePromoted:
                if (JsonSerializer.Deserialize<LeaguePromotedFeedPayload>(payloadJson, DeserializeFeedPayloadOptions) is { } lp
                    && Enum.IsDefined(typeof(LeaderboardLeague), lp.League))
                    model.League = lp.League;
                break;
            case FeedMessageType.CourseCompleted:
                if (JsonSerializer.Deserialize<CourseCompletedFeedPayload>(payloadJson, DeserializeFeedPayloadOptions) is { } cp)
                    model.ProductName = cp.ProductName;
                break;
        }
    }

    private static IReadOnlyList<FeedReactionGroupModel> BuildReactionGroups(IEnumerable<FeedItemReaction> reactions)
    {
        return reactions
            .GroupBy(r => r.ReactionType)
            .Select(g => new FeedReactionGroupModel
            {
                ReactionType = g.Key,
                Count = g.Count(),
                UserReactions = g
                    .OrderBy(r => r.ReactedAt)
                    .Select(r => new FeedUserReactionModel
                    {
                        Id = r.Id,
                        ReactionType = r.ReactionType,
                        UserId = r.UserId,
                        ReactedAt = r.ReactedAt,
                    })
                    .ToList(),
            })
            .OrderBy(g => g.ReactionType)
            .ToList();
    }
}
