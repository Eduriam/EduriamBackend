using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class DeviceTokenServiceTests
{
    [Fact]
    public async Task UnregisterAsync_WhenTokenBelongsToCurrentUser_RemovesToken()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory("device_token_unregister_remove");
        dbContext.UserDeviceTokens.Add(new UserDeviceToken
        {
            UserId = 1,
            Token = "device-token",
            CreatedAt = DateTime.UtcNow.AddMinutes(-10),
            LastSeenAt = DateTime.UtcNow.AddMinutes(-1)
        });
        await dbContext.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);

        var sut = new DeviceTokenService(dbContext, userContext);

        // Act
        await sut.UnregisterAsync(new RegisterDeviceTokenModel { Token = "device-token" });

        // Assert
        var exists = await dbContext.UserDeviceTokens.AnyAsync(x => x.Token == "device-token");
        exists.Should().BeFalse();
    }

    [Fact]
    public async Task UnregisterAsync_WhenTokenDoesNotExist_DoesNothing()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory("device_token_unregister_missing");
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);

        var sut = new DeviceTokenService(dbContext, userContext);

        // Act
        Func<Task> act = async () => await sut.UnregisterAsync(new RegisterDeviceTokenModel { Token = "missing-token" });

        // Assert
        await act.Should().NotThrowAsync();
        var count = await dbContext.UserDeviceTokens.CountAsync();
        count.Should().Be(0);
    }

    [Fact]
    public async Task UnregisterAsync_WhenTokenBelongsToAnotherUser_DoesNotRemoveToken()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory("device_token_unregister_ownership");
        dbContext.UserDeviceTokens.Add(new UserDeviceToken
        {
            UserId = 2,
            Token = "shared-device-token",
            CreatedAt = DateTime.UtcNow.AddMinutes(-5),
            LastSeenAt = DateTime.UtcNow
        });
        await dbContext.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(1);

        var sut = new DeviceTokenService(dbContext, userContext);

        // Act
        await sut.UnregisterAsync(new RegisterDeviceTokenModel { Token = "shared-device-token" });

        // Assert
        var token = await dbContext.UserDeviceTokens.SingleOrDefaultAsync(x => x.Token == "shared-device-token");
        token.Should().NotBeNull();
        token!.UserId.Should().Be(2);
    }
}
