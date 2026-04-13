using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class StreakService(AppDbContext dbContext) : IStreakService
{
    private static readonly int[] MilestoneDays = [10, 50, 100, 200, 500, 1000];

    public async Task<IReadOnlyList<int>> ApplyAfterStudySessionCompletedAsync(int userId)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);
        var today = DateTime.UtcNow.Date;
        var last = user.LastSessionDate?.Date;

        if (last == today)
            return [];

        if (last is null)
        {
            user.Streak = 1;
        }
        else if (last == today.AddDays(-1))
        {
            user.Streak++;
        }
        else
        {
            user.Streak = 1;
        }

        user.LastSessionDate = today;

        var milestones = new List<int>();
        foreach (var m in MilestoneDays)
        {
            if (user.Streak == m)
                milestones.Add(m);
        }

        return milestones;
    }
}
