using Eduriam.Application.Exceptions;
using Eduriam.Data.Data;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserChestService(AppDbContext dbContext, ICurrentUserContext userContext) : IUserChestService
{
    public async Task OpenAsync(int userChestId)
    {
        var chest = await dbContext.UserChests
            .FirstOrDefaultAsync(x => x.Id == userChestId && x.UserId == userContext.UserId)
            ?? throw new NotFoundException("User chest not found.");

        if (chest.OpenedAt.HasValue)
            throw new HandledException("Chest is already opened.");

        var user = await dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userContext.UserId)
            ?? throw new NotFoundException("User does not exist.");

        chest.OpenedAt = DateTime.UtcNow;
        user.Balance += chest.Value;

        await dbContext.SaveChangesAsync();
    }

    public async Task DoubleAsync(int userChestId)
    {
        var chest = await dbContext.UserChests
            .FirstOrDefaultAsync(x => x.Id == userChestId && x.UserId == userContext.UserId)
            ?? throw new NotFoundException("User chest not found.");

        if (!chest.OpenedAt.HasValue)
            throw new HandledException("Chest must be opened before it can be doubled.");

        if (chest.DoubledAt.HasValue)
            throw new HandledException("Chest reward is already doubled.");

        var user = await dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userContext.UserId)
            ?? throw new NotFoundException("User does not exist.");

        chest.DoubledAt = DateTime.UtcNow;
        user.Balance += chest.Value;

        await dbContext.SaveChangesAsync();
    }
}

