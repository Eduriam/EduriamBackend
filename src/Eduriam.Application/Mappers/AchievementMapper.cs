using Eduriam.Application.Models.Achievements;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class AchievementMapper
{
    [MapProperty(nameof(Achievement.Id), nameof(UserAchievementModel.AchievementId))]
    [MapperIgnoreTarget(nameof(UserAchievementModel.UnlockedAt))]
    private partial UserAchievementModel MapAchievementBase(Achievement achievement);

    public UserAchievementModel ToUserAchievementModel(Achievement achievement, DateTime? unlockedAt)
    {
        var m = MapAchievementBase(achievement);
        m.UnlockedAt = unlockedAt;
        return m;
    }
}
