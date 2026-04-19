using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace Eduriam.Application.Services.Implementations;

public sealed class ExternalClientsAuthService(AppDbContext dbContext, IOptionsSnapshot<ClientJwtOptions> clientJwtOptions)
    : IExternalClientsAuthService
{
    public async Task<string> AuthenticateAsync(string clientId, string clientSecret, ExternalClientType clientType)
    {
        var client = await dbContext.ExternalApiClients.FirstOrDefaultAsync(c =>
                c.ClientId == clientId && c.Type == clientType)
            ?? throw new UnauthorizedException(ErrorCodes.Auth.InvalidClientCredentials);

        if (!VerifySecret(clientSecret, client.ClientSecret))
            throw new UnauthorizedException(ErrorCodes.Auth.InvalidClientCredentials);

        if (client.ExpirationDate < DateTime.UtcNow)
            throw new UnauthorizedException(ErrorCodes.Auth.ClientCredentialsExpired);

        var (jwtSection, role) = ResolveAuthProfile(clientType);
        var jwt = clientJwtOptions.Get(jwtSection);
        return CreateToken(client.ClientId, client.Name, role, jwt);
    }

    private static (string JwtSection, string Role) ResolveAuthProfile(ExternalClientType clientType) =>
        clientType switch
        {
            ExternalClientType.Cms => (ClientJwtOptions.CmsApiJwtSection, "CmsClient"),
            ExternalClientType.Internal => (ClientJwtOptions.InternalApiJwtSection, "InternalClient"),
            _ => throw new ArgumentOutOfRangeException(nameof(clientType), clientType, "Unsupported external client type.")
        };

    private static string CreateToken(string clientId, string clientName, string role, ClientJwtOptions jwtOptions)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, clientId),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(ClaimTypes.Name, clientName),
            new(ClaimTypes.Role, role)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Issuer = jwtOptions.Issuer,
            Audience = jwtOptions.Audience,
            Expires = DateTime.UtcNow.AddMinutes(jwtOptions.TokenExpirationMinutes),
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
