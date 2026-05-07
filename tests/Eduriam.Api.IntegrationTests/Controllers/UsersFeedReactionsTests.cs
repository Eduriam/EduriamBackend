using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Errors;
using Eduriam.Application.Models.Feed;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Api.IntegrationTests.Controllers;

public sealed class UsersFeedReactionsTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task PutFeedReaction_WhenViewerDoesNotFollowActor_Returns403WithFeedItemForbiddenCode()
    {
        // Arrange
        var (actorId, _) = await SignUpAndConfirmAsync($"actor_{Guid.NewGuid():N}@example.com", "Password_123", "Actor");
        var (_, viewerAuth) = await SignUpAndConfirmAsync($"viewer_{Guid.NewGuid():N}@example.com", "Password_123", "Viewer");
        SetBearerToken(viewerAuth.AccessToken);

        var feedItemId = await SeedFeedItemAsync(actorId, DateTime.UtcNow);

        // Act
        var response = await Client!.PutAsync(
            $"/api/users/me/feed/{feedItemId}/reactions/{(int)FeedReactionType.Heart}",
            content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Feed.FeedItemForbidden);
    }

    [SkippableFact]
    public async Task PutFeedReaction_WhenFeedItemIsStale_Returns403WithFeedItemForbiddenCode()
    {
        // Arrange
        var (actorId, _) = await SignUpAndConfirmAsync($"actor_{Guid.NewGuid():N}@example.com", "Password_123", "Actor");
        var (viewerId, viewerAuth) = await SignUpAndConfirmAsync($"viewer_{Guid.NewGuid():N}@example.com", "Password_123", "Viewer");
        SetBearerToken(viewerAuth.AccessToken);
        await AddFollowAsync(viewerId, actorId);

        var staleFeedItemId = await SeedFeedItemAsync(actorId, DateTime.UtcNow.AddDays(-30));

        // Act
        var response = await Client!.PutAsync(
            $"/api/users/me/feed/{staleFeedItemId}/reactions/{(int)FeedReactionType.Heart}",
            content: null);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Feed.FeedItemForbidden);
    }

    [SkippableFact]
    public async Task PutFeedReaction_WhenChangingReactionType_UpdatesExistingRow_DoesNotInsertSecondOne()
    {
        // Arrange
        var (actorId, _) = await SignUpAndConfirmAsync($"actor_{Guid.NewGuid():N}@example.com", "Password_123", "Actor");
        var (viewerId, viewerAuth) = await SignUpAndConfirmAsync($"viewer_{Guid.NewGuid():N}@example.com", "Password_123", "Viewer");
        SetBearerToken(viewerAuth.AccessToken);
        await AddFollowAsync(viewerId, actorId);

        var feedItemId = await SeedFeedItemAsync(actorId, DateTime.UtcNow);

        // Act
        var firstResp = await Client!.PutAsync(
            $"/api/users/me/feed/{feedItemId}/reactions/{(int)FeedReactionType.Heart}",
            content: null);
        var secondResp = await Client!.PutAsync(
            $"/api/users/me/feed/{feedItemId}/reactions/{(int)FeedReactionType.ClappingHands}",
            content: null);

        // Assert
        firstResp.StatusCode.Should().Be(HttpStatusCode.NoContent);
        secondResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        await WithDbContextAsync(async db =>
        {
            var rows = await db.FeedItemReactions.AsNoTracking()
                .Where(r => r.FeedItemId == feedItemId && r.UserId == viewerId)
                .ToListAsync();
            rows.Should().HaveCount(1);
            rows[0].ReactionType.Should().Be(FeedReactionType.ClappingHands);
        });
    }

    [SkippableFact]
    public async Task DeleteFeedReaction_AfterPut_RemovesRow()
    {
        // Arrange
        var (actorId, _) = await SignUpAndConfirmAsync($"actor_{Guid.NewGuid():N}@example.com", "Password_123", "Actor");
        var (viewerId, viewerAuth) = await SignUpAndConfirmAsync($"viewer_{Guid.NewGuid():N}@example.com", "Password_123", "Viewer");
        SetBearerToken(viewerAuth.AccessToken);
        await AddFollowAsync(viewerId, actorId);

        var feedItemId = await SeedFeedItemAsync(actorId, DateTime.UtcNow);

        var putResp = await Client!.PutAsync(
            $"/api/users/me/feed/{feedItemId}/reactions/{(int)FeedReactionType.Heart}",
            content: null);
        putResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Act
        var deleteResp = await Client!.DeleteAsync(
            $"/api/users/me/feed/{feedItemId}/reactions/{(int)FeedReactionType.Heart}");

        // Assert
        deleteResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        await WithDbContextAsync(async db =>
        {
            var rows = await db.FeedItemReactions.AsNoTracking()
                .Where(r => r.FeedItemId == feedItemId && r.UserId == viewerId)
                .ToListAsync();
            rows.Should().BeEmpty();
        });
    }

    [SkippableFact]
    public async Task MarkFeedSeen_WhenCalledTwiceWithSameIds_OnlyInsertsRowOnce()
    {
        // Arrange
        var (actorId, _) = await SignUpAndConfirmAsync($"actor_{Guid.NewGuid():N}@example.com", "Password_123", "Actor");
        var (viewerId, viewerAuth) = await SignUpAndConfirmAsync($"viewer_{Guid.NewGuid():N}@example.com", "Password_123", "Viewer");
        SetBearerToken(viewerAuth.AccessToken);
        await AddFollowAsync(viewerId, actorId);

        var feedItemId = await SeedFeedItemAsync(actorId, DateTime.UtcNow);
        var payload = new MarkFeedSeenModel { FeedItemIds = [feedItemId] };

        // Act
        var firstResp = await Client!.PostAsJsonAsync(TestRoutes.Users.MeFeedMarkSeen, payload);
        var secondResp = await Client!.PostAsJsonAsync(TestRoutes.Users.MeFeedMarkSeen, payload);

        // Assert
        firstResp.StatusCode.Should().Be(HttpStatusCode.NoContent);
        secondResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        await WithDbContextAsync(async db =>
        {
            var seenCount = await db.FeedItemSeens.AsNoTracking()
                .CountAsync(s => s.ViewerUserId == viewerId && s.FeedItemId == feedItemId);
            seenCount.Should().Be(1);
        });
    }

    private async Task<int> SeedFeedItemAsync(int actorUserId, DateTime publishedAt)
    {
        return await WithDbContextAsync(async db =>
        {
            var feedItem = new FeedItem
            {
                ActorUserId = actorUserId,
                MessageType = FeedMessageType.StreakMilestone,
                PayloadJson = "{}",
                PublishedAt = DateTime.SpecifyKind(publishedAt, DateTimeKind.Utc),
            };
            db.FeedItems.Add(feedItem);
            await db.SaveChangesAsync();
            return feedItem.Id;
        });
    }

    private async Task AddFollowAsync(int followerId, int followeeId)
    {
        await WithDbContextAsync(async db =>
        {
            db.Following.Add(new UserFollow
            {
                FollowerId = followerId,
                FolloweeId = followeeId,
            });
            await db.SaveChangesAsync();
        });
    }
}
