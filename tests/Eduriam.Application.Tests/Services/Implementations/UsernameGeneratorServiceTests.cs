using Eduriam.Application.Errors;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using FluentAssertions;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class UsernameGeneratorServiceTests
{
    [Fact]
    public async Task GenerateUniqueUsernameAsync_WhenNoCollision_ReturnsNonEmptyUsername()
    {
        // Arrange
        var userManager = UserManagerSubstitute.Create();
        userManager.FindByNameAsync(Arg.Any<string>()).Returns((User?)null);

        var service = new UsernameGeneratorService(userManager);

        // Act
        var username = await service.GenerateUniqueUsernameAsync("Test User");

        // Assert
        username.Should().NotBeNullOrWhiteSpace();
        username.Should().MatchRegex("^[a-zA-Z0-9]+$");
        username.Length.Should().BeLessThanOrEqualTo(User.UserNameMaxLength);
    }

    [Fact]
    public async Task GenerateUniqueUsernameAsync_WhenAllCandidatesCollide_ThrowsHandledException()
    {
        // Arrange
        var userManager = UserManagerSubstitute.Create();
        userManager.FindByNameAsync(Arg.Any<string>()).Returns(new User());

        var service = new UsernameGeneratorService(userManager);

        // Act
        var act = () => service.GenerateUniqueUsernameAsync("Test User");

        // Assert
        var ex = await act.Should().ThrowAsync<HandledException>();
        ex.Which.Code.Should().Be(ErrorCodes.Auth.FailedToGenerateUniqueUsername);
    }
}

