using System.Security.Claims;
using System.Text;
using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Options;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class ExternalClientsAuthServiceTests
{
    [Fact]
    public async Task AuthenticateAsync_WhenClientNotFound_ThrowsUnauthorizedException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        var cmsOptions = CreateOptionsSnapshot(new CmsJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_1234",
            Issuer = "issuer",
            Audience = "aud",
            TokenExpirationMinutes = 60,
        });
        var internalOptions = CreateOptionsSnapshot(new InternalJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_5678",
            Issuer = "issuer2",
            Audience = "aud2",
            TokenExpirationMinutes = 60,
        });

        var service = new ExternalClientsAuthService(dbContext, cmsOptions, internalOptions);

        // Act
        var act = async () => await service.AuthenticateAsync("missing", "secret", ExternalClientType.Cms);

        // Assert
        var ex = await act.Should().ThrowAsync<UnauthorizedException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.InvalidClientCredentials);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenSecretMismatch_ThrowsUnauthorizedException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        dbContext.ExternalApiClients.Add(new ExternalApiClient
        {
            ClientId = "c1",
            ClientSecret = ExternalClientsAuthService.HashSecret("correct"),
            Name = "Client 1",
            ExpirationDate = DateTime.UtcNow.AddMinutes(5),
            Type = ExternalClientType.Cms
        });
        await dbContext.SaveChangesAsync();

        var cmsOptions = CreateOptionsSnapshot(new CmsJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_1234",
            Issuer = "issuer",
            Audience = "aud",
            TokenExpirationMinutes = 60,
        });
        var internalOptions = CreateOptionsSnapshot(new InternalJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_5678",
            Issuer = "issuer2",
            Audience = "aud2",
            TokenExpirationMinutes = 60,
        });

        var service = new ExternalClientsAuthService(dbContext, cmsOptions, internalOptions);

        // Act
        var act = async () => await service.AuthenticateAsync("c1", "wrong", ExternalClientType.Cms);

        // Assert
        var ex = await act.Should().ThrowAsync<UnauthorizedException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.InvalidClientCredentials);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenClientExpired_ThrowsUnauthorizedException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        dbContext.ExternalApiClients.Add(new ExternalApiClient
        {
            ClientId = "c1",
            ClientSecret = ExternalClientsAuthService.HashSecret("secret"),
            Name = "Client 1",
            ExpirationDate = DateTime.UtcNow.AddMinutes(-1),
            Type = ExternalClientType.Internal
        });
        await dbContext.SaveChangesAsync();

        var cmsOptions = CreateOptionsSnapshot(new CmsJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_1234",
            Issuer = "issuer",
            Audience = "aud",
            TokenExpirationMinutes = 60,
        });
        var internalOptions = CreateOptionsSnapshot(new InternalJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_5678",
            Issuer = "issuer2",
            Audience = "aud2",
            TokenExpirationMinutes = 60,
        });

        var service = new ExternalClientsAuthService(dbContext, cmsOptions, internalOptions);

        // Act
        var act = async () => await service.AuthenticateAsync("c1", "secret", ExternalClientType.Internal);

        // Assert
        var ex = await act.Should().ThrowAsync<UnauthorizedException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.ClientCredentialsExpired);
    }

    [Fact]
    public async Task AuthenticateAsync_WhenValidCmsClient_ReturnsJwtWithExpectedClaims()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        dbContext.ExternalApiClients.Add(new ExternalApiClient
        {
            ClientId = "cms-1",
            ClientSecret = ExternalClientsAuthService.HashSecret("secret"),
            Name = "CMS Client",
            ExpirationDate = DateTime.UtcNow.AddMinutes(10),
            Type = ExternalClientType.Cms
        });
        await dbContext.SaveChangesAsync();

        var cmsJwt = new CmsJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_1234",
            Issuer = "cms-issuer",
            Audience = "cms-aud",
            TokenExpirationMinutes = 60,
        };
        var cmsOptions = CreateOptionsSnapshot(cmsJwt);
        var internalOptions = CreateOptionsSnapshot(new InternalJwtOptions
        {
            Key = "test_key_test_key_test_key_test_key_5678",
            Issuer = "int-issuer",
            Audience = "int-aud",
            TokenExpirationMinutes = 60,
        });

        var service = new ExternalClientsAuthService(dbContext, cmsOptions, internalOptions);

        // Act
        var token = await service.AuthenticateAsync("cms-1", "secret", ExternalClientType.Cms);

        // Assert
        var validated = ValidateToken(token, cmsJwt);
        var claims = validated.ClaimsIdentity.Claims.ToDictionary(c => c.Type, c => c.Value);

        claims[JwtRegisteredClaimNames.Sub].Should().Be("cms-1");
        claims[ClaimTypes.Name].Should().Be("CMS Client");
        claims[ClaimTypes.Role].Should().Be("CmsClient");
    }

    private static IOptionsSnapshot<T> CreateOptionsSnapshot<T>(T value) where T : class, new()
    {
        var options = Substitute.For<IOptionsSnapshot<T>>();
        options.Value.Returns(value);
        return options;
    }

    private static TokenValidationResult ValidateToken(string token, ClientJwtOptionsBase jwt)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key));
        var parameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(5),
        };

        var handler = new JsonWebTokenHandler();
        var result = handler.ValidateTokenAsync(token, parameters).GetAwaiter().GetResult();
        result.IsValid.Should().BeTrue(result.Exception?.ToString());
        return result;
    }
}

