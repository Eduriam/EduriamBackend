using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Errors;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Services.Implementations;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;

namespace Eduriam.Api.IntegrationTests.Controllers.Internal;

public sealed class InternalAuthControllerTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task GetToken_WhenValidInternalCredentials_ReturnsAccessToken()
    {
        // Arrange
        await EnsureStartedAsync();
        var (clientId, clientSecret) = await SeedClientAsync(ExternalClientType.Internal);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Internal.AuthToken,
            new ClientCredentialsAuthorizeModel { ClientId = clientId, ClientSecret = clientSecret });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<TokenResponseModel>();
        body.Should().NotBeNull();
        body!.AccessToken.Should().NotBeNullOrWhiteSpace();
    }

    [SkippableFact]
    public async Task GetToken_WhenWrongSecret_Returns401WithInvalidClientCredentialsCode()
    {
        // Arrange
        await EnsureStartedAsync();
        var (clientId, _) = await SeedClientAsync(ExternalClientType.Internal);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Internal.AuthToken,
            new ClientCredentialsAuthorizeModel { ClientId = clientId, ClientSecret = "wrong-secret" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Auth.InvalidClientCredentials);
    }

    [SkippableFact]
    public async Task GetToken_WhenClientExpired_Returns401WithClientCredentialsExpiredCode()
    {
        // Arrange
        await EnsureStartedAsync();
        var (clientId, clientSecret) = await SeedClientAsync(ExternalClientType.Internal,
            expirationDate: DateTime.UtcNow.AddDays(-1));

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Internal.AuthToken,
            new ClientCredentialsAuthorizeModel { ClientId = clientId, ClientSecret = clientSecret });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Auth.ClientCredentialsExpired);
    }

    [SkippableFact]
    public async Task GetToken_WhenCmsClientHitsInternalTokenEndpoint_Returns401()
    {
        // Arrange
        await EnsureStartedAsync();
        var (clientId, clientSecret) = await SeedClientAsync(ExternalClientType.Cms);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Internal.AuthToken,
            new ClientCredentialsAuthorizeModel { ClientId = clientId, ClientSecret = clientSecret });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Auth.InvalidClientCredentials);
    }

    private async Task<(string clientId, string clientSecret)> SeedClientAsync(ExternalClientType type,
        DateTime? expirationDate = null)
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
                ExpirationDate = expirationDate ?? DateTime.UtcNow.AddDays(7),
                Type = type,
            });
            await db.SaveChangesAsync();
        });

        return (clientId, clientSecret);
    }
}
