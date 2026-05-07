using Eduriam.Application.Models.Users;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class DeviceTokenService(AppDbContext dbContext, ICurrentUserContext userContext) : IDeviceTokenService
{
    public async Task RegisterAsync(RegisterDeviceTokenModel model)
    {
        var token = model.Token.Trim();
        var utcNow = DateTime.UtcNow;

        var existing = await dbContext.UserDeviceTokens
            .FirstOrDefaultAsync(x => x.Token == token);
        if (existing is null)
        {
            dbContext.UserDeviceTokens.Add(new UserDeviceToken
            {
                UserId = userContext.UserId,
                Token = token,
                CreatedAt = utcNow,
                LastSeenAt = utcNow
            });
        }
        else
        {
            existing.UserId = userContext.UserId;
            existing.LastSeenAt = utcNow;
        }

        await dbContext.SaveChangesAsync();
    }

    public async Task UnregisterAsync(RegisterDeviceTokenModel model)
    {
        var token = model.Token.Trim();
        var existing = await dbContext.UserDeviceTokens
            .FirstOrDefaultAsync(x => x.UserId == userContext.UserId && x.Token == token);
        if (existing is null)
            return;

        dbContext.UserDeviceTokens.Remove(existing);
        await dbContext.SaveChangesAsync();
    }
}
