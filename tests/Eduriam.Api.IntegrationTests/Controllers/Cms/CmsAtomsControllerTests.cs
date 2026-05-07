using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Errors;
using Eduriam.Application.Models.Atoms;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Services.Implementations;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using FluentAssertions;

namespace Eduriam.Api.IntegrationTests.Controllers.Cms;

public sealed class CmsAtomsControllerTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task CreateAtom_WithoutBearerToken_Returns401()
    {
        // Arrange
        await EnsureStartedAsync();

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Cms.Atoms, new AtomCreateModel { ObjectiveName = "Test atom" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [SkippableFact]
    public async Task CreateAtom_WithApiUserBearerToken_Returns401()
    {
        // Arrange
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var (_, auth) = await SignUpAndConfirmAsync(email, "Password_123", "Test User");
        SetBearerToken(auth.AccessToken);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Cms.Atoms, new AtomCreateModel { ObjectiveName = "Test atom" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [SkippableFact]
    public async Task CreateAtom_WithInternalBearerToken_Returns401()
    {
        // Arrange
        await EnsureStartedAsync();
        var internalBearer = await IssueExternalClientBearerAsync(ExternalClientType.Internal, TestRoutes.Internal.AuthToken);
        SetBearerToken(internalBearer);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Cms.Atoms, new AtomCreateModel { ObjectiveName = "Test atom" });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [SkippableFact]
    public async Task CreateAtom_WithCmsBearer_AndValidModel_ReturnsCreatedId_AndAtomIsRetrievable()
    {
        // Arrange
        await EnsureStartedAsync();
        var cmsBearer = await IssueExternalClientBearerAsync(ExternalClientType.Cms, TestRoutes.Cms.AuthToken);
        SetBearerToken(cmsBearer);

        var objectiveName = $"Atom-{Guid.NewGuid():N}";

        // Act
        var createResponse = await Client!.PostAsJsonAsync(TestRoutes.Cms.Atoms, new AtomCreateModel { ObjectiveName = objectiveName });
        var createdId = await createResponse.Content.ReadFromJsonAsync<int>();
        var getResponse = await Client!.GetAsync($"{TestRoutes.Cms.Atoms}/{createdId}");
        var atom = await getResponse.Content.ReadFromJsonAsync<AtomModel>();

        // Assert
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        createdId.Should().BeGreaterThan(0);

        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        atom.Should().NotBeNull();
        atom!.Id.Should().Be(createdId);
        atom.ObjectiveName.Should().Be(objectiveName);
    }

    [SkippableFact]
    public async Task CreateAtom_WithCmsBearer_AndInvalidModel_ReturnsBadRequestWithValidationCode()
    {
        // Arrange
        await EnsureStartedAsync();
        var cmsBearer = await IssueExternalClientBearerAsync(ExternalClientType.Cms, TestRoutes.Cms.AuthToken);
        SetBearerToken(cmsBearer);

        // Act
        var response = await Client!.PostAsJsonAsync(TestRoutes.Cms.Atoms, new AtomCreateModel { ObjectiveName = string.Empty });

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        var pd = await response.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Code.Should().Be(ErrorCodes.Common.ValidationFailed);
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
