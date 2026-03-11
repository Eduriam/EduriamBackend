using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace Eduriam.Application.Services.Implementations;

public class TokenService(
    IJwtService jwtService,
    IOptions<JwtOptions> jwtOptions,
    UserManager<User> userManager,
    AppDbContext dbContext) : ITokenService
{
    public string HashToken(string token)
    {
        var inputBytes = Encoding.UTF8.GetBytes(token);
        var inputHash = SHA256.HashData(inputBytes);
        return Convert.ToHexString(inputHash);
    }

    public string CreateAndSaveRefreshToken(User user)
    {
        var token = jwtService.CreateRefreshToken();
        var tokenHash = HashToken(token);

        var userToken = new UserToken
        {
            UserId = user.Id,
            RefreshToken = tokenHash,
            ExpirationDate = DateTime.UtcNow.AddMinutes(jwtOptions.Value.RefreshTokenExpirationMinutes)
        };

        dbContext.UserRefreshTokens.Add(userToken);

        return token;
    }

    public async Task<AuthUserResponseModel> BuildAuthResponseAsync(User user)
    {
        var roles = await userManager.GetRolesAsync(user);

        return new AuthUserResponseModel
        {
            AccessToken = jwtService.CreateAccessToken(user, roles.ToList()),
            RefreshToken = CreateAndSaveRefreshToken(user)
        };
    }
}
