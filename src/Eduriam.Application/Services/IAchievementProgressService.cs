namespace Eduriam.Application.Services;

public interface IAchievementProgressService
{
    Task<IReadOnlyList<AchievementLevelUpNotification>> AddLessonCompletionsAsync(int userId, int delta);
    Task<IReadOnlyList<AchievementLevelUpNotification>> AddReviewCompletionsAsync(int userId, int delta);
    Task<IReadOnlyList<AchievementLevelUpNotification>> AddCourseCompletionsAsync(int userId, int delta);
    Task<IReadOnlyList<AchievementLevelUpNotification>> AddPerfectLessonCompletionsAsync(int userId, int delta);
    Task<IReadOnlyList<AchievementLevelUpNotification>> AddFeedReactionsAsync(int userId, int delta);
    Task<IReadOnlyList<AchievementLevelUpNotification>> SyncStreakDaysAsync(int userId);
    Task<IReadOnlyList<AchievementLevelUpNotification>> SyncLeagueTierAsync(int userId);
    Task<IReadOnlyList<AchievementLevelUpNotification>> OnLeagueFirstPlaceAnyAsync(int userId);
    Task<IReadOnlyList<AchievementLevelUpNotification>> OnLeagueFirstPlaceMythicAsync(int userId);
}
