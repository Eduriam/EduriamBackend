using Eduriam.Application.Models.Achievements;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Services;

public interface IAchievementService
{
    Task<IReadOnlyList<UserAchievementModel>> GetMyAchievementsAsync();
    Task UnlockAchievementAsync(AchievementType achievementType);
}
