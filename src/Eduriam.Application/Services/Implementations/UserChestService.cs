using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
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
            ?? throw new NotFoundException(ErrorCodes.UserChestNotFound);

        if (chest.OpenedAt.HasValue)
            throw new HandledException(ErrorCodes.ChestAlreadyOpened);

        var user = await dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userContext.UserId)
            ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        chest.OpenedAt = DateTime.UtcNow;
        user.Balance += chest.Value;

        await dbContext.SaveChangesAsync();
    }

    public async Task DoubleAsync(int userChestId)
    {
        var chest = await dbContext.UserChests
            .FirstOrDefaultAsync(x => x.Id == userChestId && x.UserId == userContext.UserId)
            ?? throw new NotFoundException(ErrorCodes.UserChestNotFound);

        if (!chest.OpenedAt.HasValue)
            throw new HandledException(ErrorCodes.ChestMustBeOpenedBeforeDoubling);

        if (chest.DoubledAt.HasValue)
            throw new HandledException(ErrorCodes.ChestRewardAlreadyDoubled);

        var user = await dbContext.Users
            .FirstOrDefaultAsync(x => x.Id == userContext.UserId)
            ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        chest.DoubledAt = DateTime.UtcNow;
        user.Balance += chest.Value;

        await dbContext.SaveChangesAsync();
    }
}

