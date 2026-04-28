using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Application.Models.Users;
using Eduriam.Data.Data;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Eduriam.Api.IntegrationTests.Controllers;

public sealed class UsersControllerTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task UnregisterDevice_WhenAuthenticated_RemovesTokenAndReturnsNoContent()
    {
        // Arrange
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var password = "Password_123";
        var name = "Test User";
        var token = $"device_{Guid.NewGuid():N}";

        var (_, auth) = await SignUpAndConfirmAsync(email, password, name);
        SetBearerToken(auth.AccessToken);

        var registerResponse = await Client!.PostAsJsonAsync("/api/users/me/devices", new RegisterDeviceTokenModel { Token = token });
        registerResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // Act
        using var request = new HttpRequestMessage(HttpMethod.Delete, "/api/users/me/devices")
        {
            Content = JsonContent.Create(new RegisterDeviceTokenModel { Token = token })
        };
        var unregisterResponse = await Client!.SendAsync(request);

        // Assert
        unregisterResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        await using var scope = Factory!.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var tokenExists = await dbContext.UserDeviceTokens
            .AnyAsync(x => x.Token == token);
        tokenExists.Should().BeFalse();
    }

}
