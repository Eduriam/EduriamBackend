using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Tests.TestHelpers;
using Eduriam.Data.Entities;
using Eduriam.Data.Identity;
using FluentAssertions;
using FluentValidation;
using NSubstitute;

namespace Eduriam.Application.Tests.Services.Implementations;

public sealed class UserServiceFollowStateTests
{
    [Fact]
    public async Task GetFollowingAsync_SetsIsFollowedBasedOnRequesterFollowing()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int requesterUserId = 1;
        const int profileUserId = 2;
        const int followedAUserId = 3;
        const int followedBUserId = 4;

        SeedUsers(dbContext, requesterUserId, profileUserId, followedAUserId, followedBUserId);
        SeedFollowRelations(dbContext,
            (profileUserId, followedAUserId),
            (profileUserId, followedBUserId),
            (requesterUserId, followedAUserId));

        var service = CreateService(dbContext, requesterUserId);

        // Act
        var result = (await service.GetFollowingAsync(profileUserId)).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().ContainSingle(x => x.Id == followedAUserId && x.IsFollowed);
        result.Should().ContainSingle(x => x.Id == followedBUserId && !x.IsFollowed);
    }

    [Fact]
    public async Task GetFollowersAsync_SetsIsFollowedBasedOnRequesterFollowing()
    {
        // Arrange
        await using var dbContext = TestDbContextFactory.CreateInMemory();
        const int requesterUserId = 1;
        const int profileUserId = 2;
        const int followerAUserId = 3;
        const int followerBUserId = 4;

        SeedUsers(dbContext, requesterUserId, profileUserId, followerAUserId, followerBUserId);
        SeedFollowRelations(dbContext,
            (followerAUserId, profileUserId),
            (followerBUserId, profileUserId),
            (requesterUserId, followerAUserId));

        var service = CreateService(dbContext, requesterUserId);

        // Act
        var result = (await service.GetFollowersAsync(profileUserId)).ToList();

        // Assert
        result.Should().HaveCount(2);
        result.Should().ContainSingle(x => x.Id == followerAUserId && x.IsFollowed);
        result.Should().ContainSingle(x => x.Id == followerBUserId && !x.IsFollowed);
    }

    private static UserService CreateService(TestAppDbContext dbContext, int currentUserId)
    {
        var userContext = Substitute.For<ICurrentUserContext>();
        userContext.UserId.Returns(currentUserId);

        var userManager = UserManagerSubstitute.Create();
        var settingsValidator = Substitute.For<IValidator<ChangeUserSettingsModel>>();
        var courseProgressComputation = Substitute.For<ICourseProgressComputation>();
        var pushNotificationService = Substitute.For<IPushNotificationService>();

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

    private static void SeedUsers(TestAppDbContext dbContext, params int[] userIds)
    {
        foreach (var userId in userIds)
        {
            dbContext.Users.Add(new User
            {
                Id = userId,
                Name = $"User {userId}",
                UserName = $"user-{userId}",
                Email = $"user{userId}@example.com"
            });
        }

        dbContext.SaveChanges();
    }

    private static void SeedFollowRelations(TestAppDbContext dbContext, params (int FollowerId, int FolloweeId)[] relations)
    {
        dbContext.Following.AddRange(relations.Select(relation => new UserFollow
        {
            FollowerId = relation.FollowerId,
            FolloweeId = relation.FolloweeId
        }));

        dbContext.SaveChanges();
    }
}
