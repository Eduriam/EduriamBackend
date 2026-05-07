using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Achievements;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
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
            .Include(a => a.Levels)
            .OrderBy(a => a.Id)
            .ToListAsync();
        var userRows = await dbContext.UserAchievements
            .AsNoTracking()
            .Include(ua => ua.HighestAchievementLevel)
            .Where(ua => ua.UserId == userId)
            .ToDictionaryAsync(ua => ua.AchievementId);

        var result = new List<UserAchievementModel>(achievements.Count);
        foreach (var a in achievements)
        {
            userRows.TryGetValue(a.Id, out var ua);
            var levels = a.Levels.OrderBy(l => l.LevelOrder).ToList();
            result.Add(achievementMapper.ToUserAchievementModel(a, levels, ua));
        }

        return result;
    }

    public async Task UnlockAchievementAsync(AchievementType achievementType)
    {
        var userId = userContext.UserId;
        var achievement = await dbContext.Achievements
                .Include(a => a.Levels)
                .FirstOrDefaultAsync(a => a.Type == achievementType)
            ?? throw new NotFoundException(ErrorCodes.Shop.AchievementNotFound);

        var maxLevel = achievement.Levels.MaxBy(l => l.LevelOrder)
            ?? throw new NotFoundException(ErrorCodes.Shop.AchievementNotFound);

        var existing = await dbContext.UserAchievements
            .FirstOrDefaultAsync(ua => ua.UserId == userId && ua.AchievementId == achievement.Id);
        if (existing is not null && existing.HighestAchievementLevelId == maxLevel.Id)
            return;

        if (existing is null)
        {
            existing = new UserAchievement
            {
                UserId = userId,
                AchievementId = achievement.Id,
                CurrentValue = maxLevel.Goal,
                HighestAchievementLevelId = maxLevel.Id,
                AchievedAt = DateTime.UtcNow,
            };
            dbContext.UserAchievements.Add(existing);
        }
        else
        {
            existing.CurrentValue = maxLevel.Goal;
            existing.HighestAchievementLevelId = maxLevel.Id;
            existing.AchievedAt = DateTime.UtcNow;
        }

        await dbContext.SaveChangesAsync();

        await noticeService.TryAddAchievementEarnedNoticeAsync(userId, achievement.Id, achievement.Name, achievement.Description,
            string.Empty);
    }
}
