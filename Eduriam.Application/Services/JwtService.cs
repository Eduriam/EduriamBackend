using Eduriam.Application.Options;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Eduriam.Application.Services;

public class JwtService(IOptions<SecurityOptions> configuration) : IJwtService
{
    private readonly SecurityOptions _configuration = configuration.Value;

    public string CreateAccessToken(User user, List<string> roles)
    {
        var token = CreateJwtToken(
            CreateClaims(user, roles),
            CreateSigningCredentials(),
            DateTime.UtcNow.AddMinutes(_configuration.AccessTokenExpirationMinutes)
        );

        var tokenHandler = new JwtSecurityTokenHandler();

        return tokenHandler.WriteToken(token);
    }

    private JwtSecurityToken CreateJwtToken(List<Claim> claims, SigningCredentials credentials, DateTime expiration)
        => new(
                _configuration.Issuer,
                _configuration.Audience,
                claims,
                expires: expiration,
                signingCredentials: credentials
           );

    private static List<Claim> CreateClaims(User user, List<string> roles)
    {
        var claims = new List<Claim> {
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString()),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.UserName!),
            new(ClaimTypes.Email, user.Email!)
        };
        foreach (var role in roles)
            claims.Add(new Claim(ClaimTypes.Role, role));

        return claims;
    }


    private SigningCredentials CreateSigningCredentials()
        => new(
                new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration.Key)
              ),
            SecurityAlgorithms.HmacSha256
        );

    public string CreateRefreshToken()
    {
        var length = 64;
        var randomNumber = new byte[length];
        var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}