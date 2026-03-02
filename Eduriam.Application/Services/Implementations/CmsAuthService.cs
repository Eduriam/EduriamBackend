using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Options;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Data;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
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
            ?? throw new UnauthorizedException("Invalid client credentials.");

        if (!VerifySecret(clientSecret, client.ClientSecret))
            throw new UnauthorizedException("Invalid client credentials.");

        if (client.ExpirationDate < DateTime.UtcNow)
            throw new UnauthorizedException("Client credentials have expired.");

        return CreateToken(client.ClientId, client.Name);
    }

    private string CreateToken(string clientId, string clientName)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, clientId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
            new(ClaimTypes.Name, clientName),
            new(ClaimTypes.Role, "CmsClient")
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_cmsApiOptions.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _cmsApiOptions.Issuer,
            audience: _cmsApiOptions.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_cmsApiOptions.TokenExpirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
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
