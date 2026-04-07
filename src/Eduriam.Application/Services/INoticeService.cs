using Eduriam.Application.Models.Notices;
using Eduriam.Data.Enums;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface INoticeService
{
    Task<PagedResult<NoticeModel>> GetMyNoticesAsync(PaginationFilter filter);
    Task DismissNoticeAsync(int noticeId);
    Task TryAddChestRewardNoticeAsync(int userId, int userChestId, int lessonId, int chestId, string chestName, int reward);
    Task TryAddAchievementEarnedNoticeAsync(int userId, int achievementId, string title, string description, string badgeIconName);
    Task TryAddStreakMilestoneNoticeAsync(int userId, int streakDays);
    Task TryAddStreakLostNoticeAsync(int userId, int previousStreakDays);
    Task TryAddStreakSavedNoticeAsync(int userId, int streakDays, int freezesLeft);
    Task TryAddLeaguePromotedNoticeAsync(int userId, LeaderboardLeague league);
    Task TryAddLeagueDemotedNoticeAsync(int userId, LeaderboardLeague league);
    Task TryAddCourseCompletedNoticeAsync(int userId, string productName);
}
