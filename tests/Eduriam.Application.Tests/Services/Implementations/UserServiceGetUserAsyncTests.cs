using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using FluentAssertions;
using FluentValidation;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class UserServiceGetUserAsyncTests
{
    [Fact]
    public async Task GetUserAsync_WhenEnergyRefreshIsDue_PersistsChanges()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemorySpy();
        const int userId = 10;

        dbContext.Users.Add(new User
        {
            Id = userId,
            Email = "u@example.com",
            UserName = "u",
            Name = "User",
            Energy = 0,
            EnergyResetAt = DateTime.UtcNow.AddDays(-2),
            CurrentLeague = LeagueType.Iron
        });
        await dbContext.SaveChangesAsync();
        dbContext.ClearReceivedCalls();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);

        var userManager = UserManagerSubstitute.Create();
        userManager.GetRolesAsync(Arg.Any<User>()).Returns(new[] { nameof(UserRole.User) });

        var settingsValidator = Substitute.For<IValidator<ChangeUserSettingsModel>>();
        var courseProgressComputation = Substitute.For<ICourseProgressComputation>();
        var pushNotificationService = Substitute.For<IPushNotificationService>();

        var service = new UserService(
            dbContext,
            userContext,
            userManager,
            new UserMapper(),
            new AchievementMapper(),
            settingsValidator,
            courseProgressComputation,
            pushNotificationService);

        // Act
        var _ = await service.GetUserAsync(userId);

        // Assert
        await dbContext.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task GetUserAsync_WhenNoRecognizedRole_ThrowsInternalServerErrorException()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int userId = 10;

        dbContext.Users.Add(new User
        {
            Id = userId,
            Email = "u@example.com",
            UserName = "u",
            Name = "User",
            Energy = 10,
            EnergyResetAt = DateTime.UtcNow,
            CurrentLeague = LeagueType.Iron
        });
        await dbContext.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);

        var userManager = UserManagerSubstitute.Create();
        userManager.GetRolesAsync(Arg.Any<User>()).Returns(Array.Empty<string>());

        var settingsValidator = Substitute.For<IValidator<ChangeUserSettingsModel>>();
        var courseProgressComputation = Substitute.For<ICourseProgressComputation>();
        var pushNotificationService = Substitute.For<IPushNotificationService>();

        var service = new UserService(
            dbContext,
            userContext,
            userManager,
            new UserMapper(),
            new AchievementMapper(),
            settingsValidator,
            courseProgressComputation,
            pushNotificationService);

        // Act
        var act = async () => await service.GetUserAsync(userId);

        // Assert
        await act.Should().ThrowAsync<InternalServerErrorException>();
    }

    [Fact]
    public async Task GetUserAsync_WhenMultipleActiveSubscriptions_SelectsOneWithLatestPeriodEnd()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int userId = 10;
        var now = DateTime.UtcNow;

        var user = new User
        {
            Id = userId,
            Email = "u@example.com",
            UserName = "u",
            Name = "User",
            Energy = 10,
            EnergyResetAt = now,
            CurrentLeague = LeagueType.Iron
        };
        user.Subscriptions.Add(new Subscription
        {
            StripeCustomerId = "cus_1",
            StripeSubscriptionId = "sub_early",
            PeriodStart = now.AddDays(-1),
            PeriodEnd = now.AddDays(2),
            Status = SubscriptionStatus.Active,
            User = user,
            UserId = userId
        });
        user.Subscriptions.Add(new Subscription
        {
            StripeCustomerId = "cus_1",
            StripeSubscriptionId = "sub_late",
            PeriodStart = now.AddDays(-1),
            PeriodEnd = now.AddDays(5),
            Status = SubscriptionStatus.Active,
            User = user,
            UserId = userId
        });

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync();

        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(userId);

        var userManager = UserManagerSubstitute.Create();
        userManager.GetRolesAsync(Arg.Any<User>()).Returns(new[] { nameof(UserRole.User) });

        var settingsValidator = Substitute.For<IValidator<ChangeUserSettingsModel>>();
        var courseProgressComputation = Substitute.For<ICourseProgressComputation>();
        var pushNotificationService = Substitute.For<IPushNotificationService>();

        var service = new UserService(
            dbContext,
            userContext,
            userManager,
            new UserMapper(),
            new AchievementMapper(),
            settingsValidator,
            courseProgressComputation,
            pushNotificationService);

        // Act
        var model = await service.GetUserAsync(userId);

        // Assert
        model.ActiveSubscription.Should().NotBeNull();
        model.ActiveSubscription!.PeriodEnd.Should().BeCloseTo(now.AddDays(5), TimeSpan.FromSeconds(2));
        model.ActiveSubscription.Status.Should().Be(SubscriptionStatus.Active);
    }
}

