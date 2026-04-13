using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Achievements;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class AchievementService(AppDbContext dbContext, ICurrentUserContext userContext, AchievementMapper achievementMapper,
    INoticeService noticeService)
    : IAchievementService
{
    public async Task<IReadOnlyList<UserAchievementModel>> GetMyAchievementsAsync()
    {
        var userId = userContext.UserId;
        var achievements = await dbContext.Achievements
            .AsNoTracking()
            .OrderBy(a => a.Id)
            .ToListAsync();
        var unlockedByAchievementId = await dbContext.UserAchievements
            .Where(ua => ua.UserId == userId)
            .ToDictionaryAsync(ua => ua.AchievementId, ua => ua.UnlockedAt);

        var result = new List<UserAchievementModel>(achievements.Count);
        foreach (var a in achievements)
        {
            unlockedByAchievementId.TryGetValue(a.Id, out var unlockedAt);
            result.Add(achievementMapper.ToUserAchievementModel(a, unlockedAt));
        }

        return result;
    }

    public async Task UnlockAchievementAsync(string achievementKey)
    {
        var userId = userContext.UserId;
        var achievement = await dbContext.Achievements.FirstOrDefaultAsync(a => a.Key == achievementKey)
            ?? throw new NotFoundException(ErrorCodes.Shop.AchievementNotFound);

        if (await dbContext.UserAchievements
                .AnyAsync(ua => ua.UserId == userId && ua.AchievementId == achievement.Id))
            return;

        dbContext.UserAchievements.Add(new UserAchievement
        {
            UserId = userId,
            AchievementId = achievement.Id,
            UnlockedAt = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync();

        await noticeService.TryAddAchievementEarnedNoticeAsync(userId, achievement.Id, achievement.Name, achievement.Description,
            achievement.Key);
    }
}
