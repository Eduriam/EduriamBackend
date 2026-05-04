using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Time;
using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class StreakService(AppDbContext dbContext, IUtcClock clock) : IStreakService
{
    private static readonly int[] MilestoneDays = [10, 50, 100, 200, 500, 1000];

    public async Task<IReadOnlyList<int>> ApplyAfterStudySessionCompletedAsync(int userId)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);
        var tz = StreakTimeZoneResolver.Resolve(user.StreakTimeZoneId);
        var localToday = DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(clock.UtcNow, tz));
        var last = user.LastStreakLocalActivityDate;

        if (last == localToday)
            return [];

        if (last is null)
        {
            user.Streak = 1;
        }
        else if (last == localToday.AddDays(-1))
        {
            user.Streak++;
        }
        else
        {
            user.Streak = 1;
        }

        user.LastStreakLocalActivityDate = localToday;

        var milestones = new List<int>();
        foreach (var m in MilestoneDays)
        {
            if (user.Streak == m)
                milestones.Add(m);
        }

        return milestones;
    }
}
