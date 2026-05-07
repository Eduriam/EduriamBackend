using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Eduriam.Application.Options;
using Eduriam.Application.Services.Implementations;
using Eduriam.Data.Entities;
using FluentAssertions;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class JwtServiceTests
{
    [Fact]
    public void CreateAccessToken_EmbedsExpectedClaimsAndRoles_AndUsesIssuerAudience_AndReasonableExpiry()
    {
        // Arrange
        var utcBefore = DateTime.UtcNow;
        var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions
        {
            Issuer = "issuer",
            Audience = "audience",
            Key = "jwt_key_for_unit_tests_jwt_key_for_unit_tests_12345",
            AccessTokenExpirationMinutes = 5
        });
        var service = new JwtService(options);

        var user = new User
        {
            Id = 42,
            UserName = "testuser",
            Email = "test@example.com"
        };
        var roles = new List<string> { "Admin", "User" };

        // Act
        var tokenString = service.CreateAccessToken(user, roles);
        var jwt = new JwtSecurityTokenHandler().ReadJwtToken(tokenString);

        // Assert
        jwt.Issuer.Should().Be("issuer");
        jwt.Audiences.Should().Contain("audience");

        jwt.Claims.Should().ContainSingle(c => c.Type == ClaimTypes.NameIdentifier && c.Value == "42");
        jwt.Claims.Should().ContainSingle(c => c.Type == ClaimTypes.Name && c.Value == "testuser");
        jwt.Claims.Should().ContainSingle(c => c.Type == ClaimTypes.Email && c.Value == "test@example.com");

        jwt.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).Should().BeEquivalentTo(roles);

        jwt.ValidTo.Should().BeAfter(utcBefore);
        jwt.ValidTo.Should().BeBefore(utcBefore.AddMinutes(5).AddSeconds(10));
    }
}

