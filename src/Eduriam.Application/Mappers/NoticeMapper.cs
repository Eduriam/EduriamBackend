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
        return entity.Type switch
        {
            NoticeType.STREAK_MILESTONE => Merge<StreakMilestoneNoticeModel>(entity, created),
            NoticeType.STREAK_LOST => Merge<StreakLostNoticeModel>(entity, created),
            NoticeType.STREAK_SAVED => Merge<StreakSavedNoticeModel>(entity, created),
            NoticeType.LEAGUE_PROMOTED => Merge<LeaguePromotedNoticeModel>(entity, created),
            NoticeType.LEAGUE_DEMOTED => Merge<LeagueDemotedNoticeModel>(entity, created),
            NoticeType.ACHIEVEMENT_EARNED => Merge<AchievementEarnedNoticeModel>(entity, created),
            NoticeType.CHEST_REWARD => Merge<ChestRewardNoticeModel>(entity, created),
            NoticeType.FREE_TRIAL => Merge<FreeTrialNoticeModel>(entity, created),
            NoticeType.FREE_TRIAL_END => Merge<FreeTrialEndNoticeModel>(entity, created),
            NoticeType.COURSE_COMPLETED => Merge<CourseCompletedNoticeModel>(entity, created),
            _ => throw new InvalidOperationException($"Unknown notice type: {entity.Type}"),
        };
    }

    private static T Merge<T>(UserNotice entity, DateTime createdAt) where T : NoticeModel, new()
    {
        var payload = JsonSerializer.Deserialize<T>(entity.PayloadJson, JsonOptions) ?? new T();
        payload.Id = entity.Id;
        payload.CreatedAt = createdAt;
        return payload;
    }
}
