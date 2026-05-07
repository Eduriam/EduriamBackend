using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Errors;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Api.IntegrationTests.Controllers;

public sealed class UsersFollowingTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task FollowUser_WhenFollowingSelf_Returns400WithCannotFollowYourselfCode()
    {
        // Arrange
        var (userId, auth) = await SignUpAndConfirmAsync($"follow_{Guid.NewGuid():N}@example.com", "Password_123", "Test User");
        SetBearerToken(auth.AccessToken);

        // Act
        var response = await Client!.PutAsync($"/api/users/me/following/{userId}", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Users.CannotFollowYourself);
    }

    [SkippableFact]
    public async Task FollowUser_WhenTargetDoesNotExist_Returns404WithUserNotFoundCode()
    {
        // Arrange
        var (_, auth) = await SignUpAndConfirmAsync($"follow_{Guid.NewGuid():N}@example.com", "Password_123", "Test User");
        SetBearerToken(auth.AccessToken);

        // Act
        var response = await Client!.PutAsync("/api/users/me/following/999999", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Auth.UserNotFound);
    }

    [SkippableFact]
    public async Task FollowUser_WhenTargetHasNewFollowerEnabled_Returns204_AndPushIsSent()
    {
        // Arrange
        var (targetId, _) = await SignUpAndConfirmAsync($"target_{Guid.NewGuid():N}@example.com", "Password_123", "Target User");
        var (_, followerAuth) = await SignUpAndConfirmAsync($"follower_{Guid.NewGuid():N}@example.com", "Password_123", "Follower User");
        SetBearerToken(followerAuth.AccessToken);
        PushNotificationService.Clear();

        // Act
        var response = await Client!.PutAsync($"/api/users/me/following/{targetId}", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);

        PushNotificationService.NewFollowerNotifications.Should().HaveCount(1);
        PushNotificationService.LastNewFollowerNotification!.FollowedUserId.Should().Be(targetId);
        PushNotificationService.LastNewFollowerNotification.FollowerName.Should().Be("Follower User");
    }

    [SkippableFact]
    public async Task FollowUser_WhenTargetHasNewFollowerDisabled_Returns204_AndPushIsNotSent()
    {
        // Arrange
        var (targetId, _) = await SignUpAndConfirmAsync($"target_{Guid.NewGuid():N}@example.com", "Password_123", "Target User");
        await DisableNewFollowerNotificationsAsync(targetId);

        var (_, followerAuth) = await SignUpAndConfirmAsync($"follower_{Guid.NewGuid():N}@example.com", "Password_123", "Follower User");
        SetBearerToken(followerAuth.AccessToken);
        PushNotificationService.Clear();

        // Act
        var response = await Client!.PutAsync($"/api/users/me/following/{targetId}", content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        PushNotificationService.NewFollowerNotifications.Should().BeEmpty();
    }

    [SkippableFact]
    public async Task FollowUser_WhenAlreadyFollowing_Returns204_AndDoesNotSendDuplicatePush()
    {
        // Arrange
        var (targetId, _) = await SignUpAndConfirmAsync($"target_{Guid.NewGuid():N}@example.com", "Password_123", "Target User");
        var (_, followerAuth) = await SignUpAndConfirmAsync($"follower_{Guid.NewGuid():N}@example.com", "Password_123", "Follower User");
        SetBearerToken(followerAuth.AccessToken);
        PushNotificationService.Clear();

        // Act
        var first = await Client!.PutAsync($"/api/users/me/following/{targetId}", content: null);
        var second = await Client!.PutAsync($"/api/users/me/following/{targetId}", content: null);

        // Assert
        first.StatusCode.Should().Be(HttpStatusCode.NoContent);
        second.StatusCode.Should().Be(HttpStatusCode.NoContent);
        PushNotificationService.NewFollowerNotifications.Should().HaveCount(1);
    }

    [SkippableFact]
    public async Task UnfollowUser_AfterFollowing_Returns204_AndRemovesRow()
    {
        // Arrange
        var (targetId, _) = await SignUpAndConfirmAsync($"target_{Guid.NewGuid():N}@example.com", "Password_123", "Target User");
        var (followerId, followerAuth) = await SignUpAndConfirmAsync($"follower_{Guid.NewGuid():N}@example.com", "Password_123", "Follower User");
        SetBearerToken(followerAuth.AccessToken);

        var followResp = await Client!.PutAsync($"/api/users/me/following/{targetId}", content: null);
        followResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Act
        var unfollowResp = await Client!.DeleteAsync($"/api/users/me/following/{targetId}");

        // Assert
        unfollowResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        await WithDbContextAsync(async db =>
        {
            var stillFollowing = await db.Following.AsNoTracking()
                .AnyAsync(f => f.FollowerId == followerId && f.FolloweeId == targetId);
            stillFollowing.Should().BeFalse();
        });
    }

    [SkippableFact]
    public async Task UnfollowUser_WhenNotFollowing_Returns204()
    {
        // Arrange
        var (targetId, _) = await SignUpAndConfirmAsync($"target_{Guid.NewGuid():N}@example.com", "Password_123", "Target User");
        var (_, followerAuth) = await SignUpAndConfirmAsync($"follower_{Guid.NewGuid():N}@example.com", "Password_123", "Follower User");
        SetBearerToken(followerAuth.AccessToken);

        // Act
        var response = await Client!.DeleteAsync($"/api/users/me/following/{targetId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private async Task DisableNewFollowerNotificationsAsync(int userId)
    {
        await WithDbContextAsync(async db =>
        {
            var prefs = await db.Preferences
                .Include(p => p.Notifications)
                .FirstAsync(p => p.UserId == userId);
            prefs.Notifications!.NewFollower = false;
            await db.SaveChangesAsync();
        });
    }
}
