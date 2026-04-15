using System.Text.Json;
using System.Text.Json.Serialization;
using Eduriam.Application.Models.Feed;
using Eduriam.Application.Models.Notices;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class FeedNoticePublisherService(AppDbContext dbContext) : IFeedNoticePublisher
{
    private static readonly JsonSerializerOptions PayloadJsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
    };

    public async Task TryPublishFeedItemFromNoticeAsync<T>(int actorUserId, NoticeType noticeType, T payload, DateTime publishedAt)
        where T : class
    {
        var mapped = TryMapNoticePayloadToFeed(noticeType, payload);
        if (mapped is null)
            return;

        if (!await dbContext.Following.AnyAsync(f => f.FolloweeId == actorUserId))
            return;

        var (messageType, feedPayloadJson) = mapped.Value;
        dbContext.FeedItems.Add(new FeedItem
        {
            ActorUserId = actorUserId,
            MessageType = messageType,
            PayloadJson = feedPayloadJson,
            PublishedAt = publishedAt,
        });
    }

    private static (FeedMessageType MessageType, string PayloadJson)? TryMapNoticePayloadToFeed<T>(NoticeType noticeType, T payload)
        where T : class
    {
        return (noticeType, payload) switch
        {
            (NoticeType.STREAK_MILESTONE, StreakMilestoneNoticeModel sm) => (
                FeedMessageType.StreakMilestone,
                JsonSerializer.Serialize(new StreakMilestoneFeedPayload { Streak = sm.StreakDays }, PayloadJsonOptions)),
            (NoticeType.ACHIEVEMENT_EARNED, AchievementEarnedNoticeModel ae) when ae.AchievementId > 0 => (
                FeedMessageType.AchievementEarned,
                JsonSerializer.Serialize(new AchievementEarnedFeedPayload { AchievementId = ae.AchievementId }, PayloadJsonOptions)),
            (NoticeType.LEAGUE_PROMOTED, LeaguePromotedNoticeModel lp) => (
                FeedMessageType.LeaguePromoted,
                JsonSerializer.Serialize(new LeaguePromotedFeedPayload { League = lp.League }, PayloadJsonOptions)),
            (NoticeType.COURSE_COMPLETED, CourseCompletedNoticeModel cc) when !string.IsNullOrWhiteSpace(cc.ProductName) => (
                FeedMessageType.CourseCompleted,
                JsonSerializer.Serialize(new CourseCompletedFeedPayload { ProductName = cc.ProductName }, PayloadJsonOptions)),
            _ => null,
        };
    }
}
