using Eduriam.Application.Options;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class TokenServiceTests
{
    [Fact]
    public void HashToken_WhenCalledWithSameValue_ReturnsSameHash()
    {
        // Arrange
        var jwtService = Substitute.For<IJwtService>();
        var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions { RefreshTokenExpirationMinutes = 60 });
        var userManager = UserManagerSubstitute.Create();

        var dbContext = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase($"token_service_{Guid.NewGuid():N}")
            .Options);

        var service = new TokenService(jwtService, options, userManager, dbContext);
        const string token = "some_refresh_token";

        // Act
        var hash1 = service.HashToken(token);
        var hash2 = service.HashToken(token);

        // Assert
        hash1.Should().Be(hash2);
        hash1.Should().MatchRegex("^[0-9A-F]{64}$");
    }
}

