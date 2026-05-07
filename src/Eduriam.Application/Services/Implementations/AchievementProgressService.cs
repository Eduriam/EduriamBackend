using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class AchievementProgressService(AppDbContext dbContext) : IAchievementProgressService
{
    public Task<IReadOnlyList<AchievementLevelUpNotification>> AddLessonCompletionsAsync(int userId, int delta)
        => AddDeltaProgressAsync(userId, AchievementType.LessonCompletions, delta);

    public Task<IReadOnlyList<AchievementLevelUpNotification>> AddReviewCompletionsAsync(int userId, int delta)
        => AddDeltaProgressAsync(userId, AchievementType.ReviewCompletions, delta);

    public Task<IReadOnlyList<AchievementLevelUpNotification>> AddCourseCompletionsAsync(int userId, int delta)
        => AddDeltaProgressAsync(userId, AchievementType.CourseCompletions, delta);

    public Task<IReadOnlyList<AchievementLevelUpNotification>> AddPerfectLessonCompletionsAsync(int userId, int delta)
        => AddDeltaProgressAsync(userId, AchievementType.PerfectLessonCompletions, delta);

    public Task<IReadOnlyList<AchievementLevelUpNotification>> AddFeedReactionsAsync(int userId, int delta)
        => AddDeltaProgressAsync(userId, AchievementType.FeedReactions, delta);

    public async Task<IReadOnlyList<AchievementLevelUpNotification>> SyncStreakDaysAsync(int userId)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return [];

        return await SetAbsoluteProgressAsync(userId, AchievementType.StreakDays, user.Streak);
    }

    public async Task<IReadOnlyList<AchievementLevelUpNotification>> SyncLeagueTierAsync(int userId)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null)
            return [];

        var value = user.CurrentLeague.HasValue ? (int)user.CurrentLeague.Value : -1;
        return await SetAbsoluteProgressAsync(userId, AchievementType.LeagueTier, value);
    }

    public Task<IReadOnlyList<AchievementLevelUpNotification>> OnLeagueFirstPlaceAnyAsync(int userId)
        => AddDeltaProgressAsync(userId, AchievementType.LeagueFirstPlaceAny, 1);

    public Task<IReadOnlyList<AchievementLevelUpNotification>> OnLeagueFirstPlaceMythicAsync(int userId)
        => AddDeltaProgressAsync(userId, AchievementType.LeagueFirstPlaceMythic, 1);

    private async Task<IReadOnlyList<AchievementLevelUpNotification>> AddDeltaProgressAsync(int userId, AchievementType achievementType,
        int delta)
    {
        if (delta <= 0)
            return [];

        var achievement = await dbContext.Achievements
            .Include(a => a.Levels)
            .FirstOrDefaultAsync(a => a.Type == achievementType);

        if (achievement is null)
            return [];

        var ua = await GetOrCreateUserAchievementAsync(userId, achievement.Id);
        ua.CurrentValue += delta;
        return RecomputeLevels(achievement, ua);
    }

    private async Task<IReadOnlyList<AchievementLevelUpNotification>> SetAbsoluteProgressAsync(int userId, AchievementType achievementType,
        int newValue)
    {
        var achievement = await dbContext.Achievements
            .Include(a => a.Levels)
            .FirstOrDefaultAsync(a => a.Type == achievementType);

        if (achievement is null)
            return [];

        var ua = await GetOrCreateUserAchievementAsync(userId, achievement.Id);
        ua.CurrentValue = newValue;
        return RecomputeLevels(achievement, ua);
    }

    private async Task<UserAchievement> GetOrCreateUserAchievementAsync(int userId, int achievementId)
    {
        var ua = await dbContext.UserAchievements
            .FirstOrDefaultAsync(x => x.UserId == userId && x.AchievementId == achievementId);
        if (ua is not null)
            return ua;

        ua = new UserAchievement
        {
            UserId = userId,
            AchievementId = achievementId,
            CurrentValue = 0,
        };
        dbContext.UserAchievements.Add(ua);
        return ua;
    }

    private static List<AchievementLevelUpNotification> RecomputeLevels(Achievement achievement, UserAchievement ua)
    {
        var sorted = achievement.Levels
            .OrderBy(l => l.LevelOrder)
            .ToList();

        AchievementLevel? newHighest = null;
        foreach (var level in sorted)
        {
            if (ua.CurrentValue >= level.Goal)
                newHighest = level;
        }

        var notifications = new List<AchievementLevelUpNotification>();
        if (newHighest is null)
            return notifications;

        if (ua.HighestAchievementLevelId == newHighest.Id)
            return notifications;

        ua.HighestAchievementLevelId = newHighest.Id;
        ua.AchievedAt = DateTime.UtcNow;
        notifications.Add(new AchievementLevelUpNotification(achievement.Id, achievement.Name, achievement.Description));
        return notifications;
    }
}
