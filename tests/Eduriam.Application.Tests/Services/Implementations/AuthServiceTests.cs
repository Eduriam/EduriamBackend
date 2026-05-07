using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class AuthServiceTests
{
    [Fact]
    public async Task SignInUserAsync_WhenWrongEmailOrPassword_ThrowsHandledException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        var userContext = Substitute.For<ICurrentUserContext>();
        var userManager = UserManagerSubstitute.Create();
        var tokenService = Substitute.For<ITokenService>();
        var emailService = Substitute.For<IEmailService>();
        var usernameGenerator = Substitute.For<IUsernameGeneratorService>();
        var userDefaultShopItemsService = Substitute.For<IUserDefaultShopItemsService>();

        var service = new AuthService(dbContext, userContext, userManager, tokenService, emailService, usernameGenerator, userDefaultShopItemsService);

        userManager.FindByEmailAsync("a@b.com").Returns((User?)null);
        var model = new LoginUserModel { Email = "a@b.com", Password = "pw" };

        // Act
        var act = async () => await service.SignInUserAsync(model);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.WrongEmailOrPassword);
    }

    [Fact]
    public async Task SignInUserAsync_WhenEmailNotConfirmed_ThrowsHandledException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        var userContext = Substitute.For<ICurrentUserContext>();
        var userManager = UserManagerSubstitute.Create();
        var tokenService = Substitute.For<ITokenService>();
        var emailService = Substitute.For<IEmailService>();
        var usernameGenerator = Substitute.For<IUsernameGeneratorService>();
        var userDefaultShopItemsService = Substitute.For<IUserDefaultShopItemsService>();

        var service = new AuthService(dbContext, userContext, userManager, tokenService, emailService, usernameGenerator, userDefaultShopItemsService);

        var user = new User { Id = 10, Email = "a@b.com", EmailConfirmed = false };
        userManager.FindByEmailAsync(user.Email!).Returns(user);
        userManager.CheckPasswordAsync(user, "pw").Returns(true);

        var model = new LoginUserModel { Email = user.Email!, Password = "pw" };

        // Act
        var act = async () => await service.SignInUserAsync(model);

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.EmailNotConfirmed);
    }

    [Fact]
    public async Task RefreshTokenAsync_WhenMissingToken_ThrowsUnauthorizedException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        var userContext = Substitute.For<ICurrentUserContext>();
        var userManager = UserManagerSubstitute.Create();
        var tokenService = Substitute.For<ITokenService>();
        var emailService = Substitute.For<IEmailService>();
        var usernameGenerator = Substitute.For<IUsernameGeneratorService>();
        var userDefaultShopItemsService = Substitute.For<IUserDefaultShopItemsService>();

        var service = new AuthService(dbContext, userContext, userManager, tokenService, emailService, usernameGenerator, userDefaultShopItemsService);

        tokenService.HashToken("rt").Returns("rt_hash");

        // Act
        var act = async () => await service.RefreshTokenAsync("rt");

        // Assert
        var ex = await act.Should().ThrowAsync<UnauthorizedException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.InvalidRefreshToken);
    }

    [Fact]
    public async Task RefreshTokenAsync_WhenRevokedTokenUsed_RevokesFamilyAndThrowsUnauthorizedException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        var userContext = Substitute.For<ICurrentUserContext>();
        var userManager = UserManagerSubstitute.Create();
        var tokenService = Substitute.For<ITokenService>();
        var emailService = Substitute.For<IEmailService>();
        var usernameGenerator = Substitute.For<IUsernameGeneratorService>();
        var userDefaultShopItemsService = Substitute.For<IUserDefaultShopItemsService>();

        var service = new AuthService(dbContext, userContext, userManager, tokenService, emailService, usernameGenerator, userDefaultShopItemsService);

        var user = new User { Id = 1, Email = "u@example.com", Name = "User", UserName = "user-1" };
        dbContext.Users.Add(user);

        var familyId = Guid.NewGuid();
        dbContext.UserRefreshTokens.AddRange(
            new UserToken
            {
                UserId = user.Id,
                User = user,
                RefreshToken = "revoked_hash",
                FamilyId = familyId,
                IsRevoked = true,
                ExpirationDate = DateTime.UtcNow.AddMinutes(5),
            },
            new UserToken
            {
                UserId = user.Id,
                User = user,
                RefreshToken = "sibling_hash",
                FamilyId = familyId,
                IsRevoked = false,
                ExpirationDate = DateTime.UtcNow.AddMinutes(5),
            });
        await dbContext.SaveChangesAsync();

        tokenService.HashToken("revoked_plain").Returns("revoked_hash");

        // Act
        var act = async () => await service.RefreshTokenAsync("revoked_plain");

        // Assert
        var ex = await act.Should().ThrowAsync<UnauthorizedException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.InvalidRefreshToken);

        var familyTokens = dbContext.UserRefreshTokens.Where(t => t.FamilyId == familyId).ToList();
        familyTokens.Should().HaveCount(2);
        familyTokens.Should().OnlyContain(t => t.IsRevoked);
    }

    [Fact]
    public async Task SignUpUserAsync_WhenCreated_EnsuresRoleAndProvisionsUserDefaults()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        var userContext = Substitute.For<ICurrentUserContext>();
        var userManager = UserManagerSubstitute.Create();
        var tokenService = Substitute.For<ITokenService>();
        var emailService = Substitute.For<IEmailService>();
        var usernameGenerator = Substitute.For<IUsernameGeneratorService>();
        var userDefaultShopItemsService = Substitute.For<IUserDefaultShopItemsService>();

        var service = new AuthService(dbContext, userContext, userManager, tokenService, emailService, usernameGenerator, userDefaultShopItemsService);

        usernameGenerator.GenerateUniqueUsernameAsync("Ada").Returns("ada-1");
        userManager.CreateAsync(Arg.Any<User>(), "pw").Returns(IdentityResult.Success);

        var createdUser = new User { Id = 123, Email = "ada@example.com", Name = "Ada", UserName = "ada-1" };
        userManager.FindByEmailAsync(createdUser.Email!).Returns(createdUser);
        userManager.IsInRoleAsync(createdUser, Arg.Any<string>()).Returns(false);

        userManager.GenerateEmailConfirmationTokenAsync(createdUser).Returns("confirm");

        tokenService.BuildAuthResponseAsync(createdUser).Returns(new AuthResponseModel { AccessToken = "at", RefreshToken = "rt" });

        var model = new RegisterUserModel { Email = createdUser.Email!, Name = createdUser.Name!, Password = "pw" };

        // Act
        var resp = await service.SignUpUserAsync(model);

        // Assert
        resp.AccessToken.Should().Be("at");
        resp.RefreshToken.Should().Be("rt");

        await userManager.Received(1).AddToRoleAsync(createdUser, Arg.Any<string>());
        await userDefaultShopItemsService.Received(1).GrantDefaultsAsync(createdUser.Id);
        await emailService.Received(1).SendRegistrationEmailAsync(createdUser.Id, createdUser.Email!, "confirm");

        dbContext.Avatars.Should().ContainSingle(a => a.UserId == createdUser.Id);
        dbContext.Preferences.Should().ContainSingle(p => p.UserId == createdUser.Id);
    }
}

