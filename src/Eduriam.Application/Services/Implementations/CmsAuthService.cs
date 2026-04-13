using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Options;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Data.Data;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Eduriam.Application.Services.Implementations;

public class CmsAuthService(
    AppDbContext dbContext,
    IOptions<CmsApiOptions> cmsApiOptions) : ICmsAuthService
{
    private readonly CmsApiOptions _cmsApiOptions = cmsApiOptions.Value;

    public async Task<string> AuthenticateAsync(string clientId, string clientSecret)
    {
        var client = await dbContext.CmsClients.FirstOrDefaultAsync(c => c.ClientId == clientId)
            ?? throw new UnauthorizedException(ErrorCodes.Auth.InvalidClientCredentials);

        if (!VerifySecret(clientSecret, client.ClientSecret))
            throw new UnauthorizedException(ErrorCodes.Auth.InvalidClientCredentials);

        if (client.ExpirationDate < DateTime.UtcNow)
            throw new UnauthorizedException(ErrorCodes.Auth.ClientCredentialsExpired);

        return CreateToken(client.ClientId, client.Name);
    }

    private string CreateToken(string clientId, string clientName)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, clientId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Name, clientName),
            new(ClaimTypes.Role, "CmsClient")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cmsApiOptions.Key));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = _cmsApiOptions.Issuer,
            Audience = _cmsApiOptions.Audience,
            Expires = DateTime.UtcNow.AddMinutes(_cmsApiOptions.TokenExpirationMinutes),
            IssuedAt = DateTime.UtcNow,
            SigningCredentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
        };

        return new JsonWebTokenHandler().CreateToken(tokenDescriptor);
    }

    private static bool VerifySecret(string providedSecret, string storedHash)
    {
        var providedHash = HashSecret(providedSecret);
        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(providedHash),
            Encoding.UTF8.GetBytes(storedHash));
    }

    public static string HashSecret(string secret)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(secret));
        return Convert.ToBase64String(bytes);
    }
}
