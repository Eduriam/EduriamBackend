using System.Text.Json;
using Eduriam.Application.Models.Notices;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Mappers;

public class NoticeMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    public NoticeModel ToNoticeModel(UserNotice entity)
    {
        var created = DateTime.SpecifyKind(entity.CreatedAt, DateTimeKind.Utc);
        var activeFrom = DateTime.SpecifyKind(entity.ActiveFrom, DateTimeKind.Utc);
        return entity.Type switch
        {
            NoticeType.STREAK_MILESTONE => Merge<StreakMilestoneNoticeModel>(entity, created, activeFrom),
            NoticeType.STREAK_LOST => Merge<StreakLostNoticeModel>(entity, created, activeFrom),
            NoticeType.STREAK_SAVED => Merge<StreakSavedNoticeModel>(entity, created, activeFrom),
            NoticeType.LEAGUE_PROMOTED => Merge<LeaguePromotedNoticeModel>(entity, created, activeFrom),
            NoticeType.LEAGUE_DEMOTED => Merge<LeagueDemotedNoticeModel>(entity, created, activeFrom),
            NoticeType.ACHIEVEMENT_EARNED => Merge<AchievementEarnedNoticeModel>(entity, created, activeFrom),
            NoticeType.CHEST_REWARD => Merge<ChestRewardNoticeModel>(entity, created, activeFrom),
            NoticeType.FREE_TRIAL => Merge<FreeTrialNoticeModel>(entity, created, activeFrom),
            NoticeType.FREE_TRIAL_END => Merge<FreeTrialEndNoticeModel>(entity, created, activeFrom),
            NoticeType.COURSE_COMPLETED => Merge<CourseCompletedNoticeModel>(entity, created, activeFrom),
            _ => throw new InvalidOperationException($"Unknown notice type: {entity.Type}"),
        };
    }

    private static T Merge<T>(UserNotice entity, DateTime createdAt, DateTime activeFrom) where T : NoticeModel, new()
    {
        var payload = JsonSerializer.Deserialize<T>(entity.PayloadJson, JsonOptions) ?? new T();
        payload.Id = entity.Id;
        payload.CreatedAt = createdAt;
        payload.ActiveFrom = activeFrom;
        return payload;
    }
}
