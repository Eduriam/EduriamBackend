using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class UserServiceFollowNotificationsTests
{
    [Fact]
    public async Task FollowUserAsync_WhenNewFollowerPreferenceEnabled_SendsPushAndCreatesNoNotice()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int currentUserId = 1;
        const int followedUserId = 2;
        SeedUsers(dbContext, currentUserId, followedUserId, newFollowerPreference: true);

        var pushNotificationService = Substitute.For<IPushNotificationService>();
        var service = CreateService(dbContext, currentUserId, pushNotificationService);

        // Act
        await service.FollowUserAsync(followedUserId);

        // Assert
        await pushNotificationService.Received(1).SendNewFollowerNotificationAsync(
            followedUserId,
            "Current User",
            Arg.Any<CancellationToken>());

        var noticeCount = await dbContext.UserNotices.CountAsync();
        noticeCount.Should().Be(0);
    }

    [Fact]
    public async Task FollowUserAsync_WhenNewFollowerPreferenceDisabled_DoesNotSendPushAndCreatesNoNotice()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int currentUserId = 1;
        const int followedUserId = 2;
        SeedUsers(dbContext, currentUserId, followedUserId, newFollowerPreference: false);

        var pushNotificationService = Substitute.For<IPushNotificationService>();
        var service = CreateService(dbContext, currentUserId, pushNotificationService);

        // Act
        await service.FollowUserAsync(followedUserId);

        // Assert
        await pushNotificationService.DidNotReceive().SendNewFollowerNotificationAsync(
            Arg.Any<int>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());

        var noticeCount = await dbContext.UserNotices.CountAsync();
        noticeCount.Should().Be(0);
    }

    [Fact]
    public async Task FollowUserAsync_WhenAlreadyFollowing_DoesNotSendPushAndCreatesNoNotice()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int currentUserId = 1;
        const int followedUserId = 2;
        SeedUsers(dbContext, currentUserId, followedUserId, newFollowerPreference: true, alreadyFollowing: true);

        var pushNotificationService = Substitute.For<IPushNotificationService>();
        var service = CreateService(dbContext, currentUserId, pushNotificationService);

        // Act
        await service.FollowUserAsync(followedUserId);

        // Assert
        await pushNotificationService.DidNotReceive().SendNewFollowerNotificationAsync(
            Arg.Any<int>(),
            Arg.Any<string>(),
            Arg.Any<CancellationToken>());

        var noticeCount = await dbContext.UserNotices.CountAsync();
        noticeCount.Should().Be(0);
    }

    private static UserService CreateService(TestAppDbContext dbContext, int currentUserId, IPushNotificationService pushNotificationService)
    {
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(currentUserId);

        var userManager = UserManagerSubstitute.Create();
        var settingsValidator = Substitute.For<IValidator<ChangeUserSettingsModel>>();
        var courseProgressComputation = Substitute.For<ICourseProgressComputation>();

        return new UserService(
            dbContext,
            userContext,
            userManager,
            new UserMapper(),
            new AchievementMapper(),
            settingsValidator,
            courseProgressComputation,
            pushNotificationService);
    }

    private static void SeedUsers(
        TestAppDbContext dbContext,
        int currentUserId,
        int followedUserId,
        bool newFollowerPreference,
        bool alreadyFollowing = false)
    {
        var currentUser = new User
        {
            Id = currentUserId,
            Name = "Current User",
            UserName = "current-user",
            Email = "current@example.com"
        };

        var followedUser = new User
        {
            Id = followedUserId,
            Name = "Followed User",
            UserName = "followed-user",
            Email = "followed@example.com",
            Preferences = new Preferences
            {
                Notifications = new NotificationPreferences
                {
                    NewFollower = newFollowerPreference
                }
            }
        };

        if (alreadyFollowing)
            followedUser.Followers.Add(currentUser);

        dbContext.Users.Add(currentUser);
        dbContext.Users.Add(followedUser);
        dbContext.SaveChanges();
    }
}
