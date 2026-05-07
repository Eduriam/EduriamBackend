using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services.Implementations;

public class TokenService(IJwtService jwtService, IOptions<JwtOptions> jwtOptions, UserManager<User> userManager, AppDbContext dbContext)
    : ITokenService
{
    public string HashToken(string token)
    {
        var inputBytes = Encoding.UTF8.GetBytes(token);
        var inputHash = SHA256.HashData(inputBytes);
        return Convert.ToHexString(inputHash);
    }

    private const int MaxActiveTokensPerUser = 5;

    private async Task<string> CreateRefreshToken(int userId, Guid? familyId = null)
    {
        var existingActiveTokens = await dbContext.UserRefreshTokens
            .Where(t => t.UserId == userId && !t.IsRevoked)
            .OrderByDescending(t => t.ExpirationDate)
            .ToListAsync();

        var token = jwtService.CreateRefreshToken();
        var tokenHash = HashToken(token);

        var userToken = new UserToken
        {
            UserId = userId,
            RefreshToken = tokenHash,
            FamilyId = familyId ?? Guid.NewGuid(),
            IsRevoked = false,
            ExpirationDate = DateTime.UtcNow.AddMinutes(jwtOptions.Value.RefreshTokenExpirationMinutes)
        };

        dbContext.UserRefreshTokens.Add(userToken);

        var maxExistingToKeep = MaxActiveTokensPerUser - 1;
        if (existingActiveTokens.Count > maxExistingToKeep)
        {
            var excessTokens = existingActiveTokens
                .Skip(maxExistingToKeep)
                .ToList();

            dbContext.UserRefreshTokens.RemoveRange(excessTokens);
        }

        return token;
    }

    public async Task<AuthResponseModel> BuildAuthResponseAsync(User user, Guid? familyId = null)
    {
        var roles = await userManager.GetRolesAsync(user);

        return new AuthResponseModel
        {
            AccessToken = jwtService.CreateAccessToken(user, roles.ToList()),
            RefreshToken = await CreateRefreshToken(user.Id, familyId)
        };
    }
}
