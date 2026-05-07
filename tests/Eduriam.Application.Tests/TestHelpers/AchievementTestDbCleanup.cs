using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Tests.TestHelpers;

internal static class AchievementTestDbCleanup
{
    public static async Task ClearAchievementDataAsync(TestAppDbContext db)
    {
        db.UserAchievements.RemoveRange(await db.UserAchievements.ToListAsync());
        db.AchievementLevels.RemoveRange(await db.AchievementLevels.ToListAsync());
        db.Achievements.RemoveRange(await db.Achievements.ToListAsync());
        await db.SaveChangesAsync();
    }
}
