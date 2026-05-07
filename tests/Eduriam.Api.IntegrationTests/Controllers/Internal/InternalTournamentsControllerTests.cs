using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Internal;
using Eduriam.Application.Services.Implementations;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;

namespace Eduriam.Api.IntegrationTests.Controllers.Internal;

public sealed class InternalTournamentsControllerTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task Settlement_WithoutBearerToken_Returns401()
    {
        // Arrange
        await EnsureStartedAsync();

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Internal.TournamentSettlement,
            new TournamentSettlementRequest());

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [SkippableFact]
    public async Task Settlement_WithCmsBearerToken_Returns401()
    {
        // Arrange
        await EnsureStartedAsync();
        var cmsBearer = await IssueExternalClientBearerAsync(ExternalClientType.Cms, TestRoutes.Cms.AuthToken);
        SetBearerToken(cmsBearer);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Internal.TournamentSettlement,
            new TournamentSettlementRequest());

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [SkippableFact]
    public async Task Settlement_WithInternalBearerToken_AndEmptyPayload_Returns204()
    {
        // Arrange
        await EnsureStartedAsync();
        var internalBearer = await IssueExternalClientBearerAsync(ExternalClientType.Internal, TestRoutes.Internal.AuthToken);
        SetBearerToken(internalBearer);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Internal.TournamentSettlement,
            new TournamentSettlementRequest());

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    private async Task<string> IssueExternalClientBearerAsync(ExternalClientType type, string tokenPath)
    {
        var clientId = $"test-{type}-{Guid.NewGuid():N}";
        var clientSecret = $"secret-{Guid.NewGuid():N}";

        await WithDbContextAsync(async db =>
        {
            db.ExternalApiClients.Add(new ExternalApiClient
            {
                ClientId = clientId,
                ClientSecret = ExternalClientsAuthService.HashSecret(clientSecret),
                Name = $"Test {type} client",
                ExpirationDate = DateTime.UtcNow.AddDays(7),
                Type = type,
            });
            await db.SaveChangesAsync();
        });

        var tokenResponse = await Client!.PostAsJsonAsync(tokenPath,
            new ClientCredentialsAuthorizeModel { ClientId = clientId, ClientSecret = clientSecret });
        tokenResponse.IsSuccessStatusCode.Should().BeTrue(await tokenResponse.Content.ReadAsStringAsync());

        var body = await tokenResponse.Content.ReadFromJsonAsync<TokenResponseModel>();
        body.Should().NotBeNull();
        return body!.AccessToken;
    }
}
