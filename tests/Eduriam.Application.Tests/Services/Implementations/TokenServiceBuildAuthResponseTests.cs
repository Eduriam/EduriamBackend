using Eduriam.Application.Options;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class TokenServiceBuildAuthResponseTests
{
    [Fact]
    public async Task BuildAuthResponseAsync_PersistsHashedRefreshToken_NotRaw()
    {
        // Arrange
        var jwt = Substitute.For<IJwtService>();
        jwt.CreateAccessToken(Arg.Any<User>(), Arg.Any<List<string>>()).Returns("access");
        jwt.CreateRefreshToken().Returns("raw_refresh_token");

        var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions { RefreshTokenExpirationMinutes = 60 });
        var userManager = UserManagerSubstitute.Create();

        await using var db = TestDbContextFactory.CreateInMemory("token_service_build_auth");
        var sut = new TokenService(jwt, options, userManager, db);

        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" };

        // Act
        var auth = await sut.BuildAuthResponseAsync(user);
        await db.SaveChangesAsync();

        // Assert
        auth.RefreshToken.Should().Be("raw_refresh_token");

        var tokenRow = await db.UserRefreshTokens.SingleAsync(t => t.UserId == 1);
        tokenRow.RefreshToken.Should().NotBe("raw_refresh_token");
        tokenRow.RefreshToken.Should().MatchRegex("^[0-9A-F]{64}$");
    }

    [Fact]
    public async Task BuildAuthResponseAsync_WhenMoreThanMaxActiveTokens_LeavesOnly5NonRevokedTokens()
    {
        // Arrange
        var jwt = Substitute.For<IJwtService>();
        jwt.CreateAccessToken(Arg.Any<User>(), Arg.Any<List<string>>()).Returns("access");

        var refreshTokens = Enumerable.Range(1, 6).Select(i => $"rt{i}").ToArray();
        jwt.CreateRefreshToken().Returns(refreshTokens[0], refreshTokens[1], refreshTokens[2], refreshTokens[3], refreshTokens[4], refreshTokens[5]);

        var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions { RefreshTokenExpirationMinutes = 60 });
        var userManager = UserManagerSubstitute.Create();

        await using var db = TestDbContextFactory.CreateInMemory("token_service_build_auth");
        var sut = new TokenService(jwt, options, userManager, db);

        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" };

        // Act
        for (var i = 0; i < 6; i++)
        {
            await sut.BuildAuthResponseAsync(user);
            await db.SaveChangesAsync();
        }

        // Assert
        var active = await db.UserRefreshTokens
            .Where(t => t.UserId == 1 && !t.IsRevoked)
            .ToListAsync();
        active.Count.Should().Be(5);
    }

    [Fact]
    public async Task BuildAuthResponseAsync_WhenFamilyIdProvided_PersistsFamilyId()
    {
        // Arrange
        var jwt = Substitute.For<IJwtService>();
        jwt.CreateAccessToken(Arg.Any<User>(), Arg.Any<List<string>>()).Returns("access");
        jwt.CreateRefreshToken().Returns("rt");

        var options = Microsoft.Extensions.Options.Options.Create(new JwtOptions { RefreshTokenExpirationMinutes = 60 });
        var userManager = UserManagerSubstitute.Create();

        await using var db = TestDbContextFactory.CreateInMemory("token_service_build_auth");
        var sut = new TokenService(jwt, options, userManager, db);

        var user = new User { Id = 1, Name = "n", UserName = "u", Email = "e@example.com" };
        var familyId = Guid.NewGuid();

        // Act
        await sut.BuildAuthResponseAsync(user, familyId);
        await db.SaveChangesAsync();

        // Assert
        var tokenRow = await db.UserRefreshTokens.SingleAsync(t => t.UserId == 1);
        tokenRow.FamilyId.Should().Be(familyId);
    }

}

