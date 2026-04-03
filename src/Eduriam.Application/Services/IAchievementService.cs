using Eduriam.Application.Models.Achievements;

namespace Eduriam.Application.Services;

public interface IAchievementService
{
    Task<IReadOnlyList<UserAchievementModel>> GetMyAchievementsAsync();
    Task UnlockAchievementAsync(string achievementKey);
}
