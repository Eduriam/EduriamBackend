using System.Net.Http.Headers;
using System.Net.Http.Json;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Api.IntegrationTests.TestDoubles;
using Eduriam.Data.Data;
using FluentAssertions;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.DependencyInjection;

namespace Eduriam.Api.IntegrationTests.Infrastructure;

[Collection(IntegrationTestCollection.CollectionName)]
public abstract class IntegrationTestBase : IAsyncLifetime
{
    private readonly PostgresContainerFixture _postgres;
    protected EduriamApiFactory? Factory { get; private set; }
    protected HttpClient? Client { get; private set; }
    protected TestEmailService EmailService
        => Factory?.TestEmailService ?? throw new InvalidOperationException("Factory not initialized. Call EnsureStartedAsync first.");
    protected TestPushNotificationService PushNotificationService
        => Factory?.TestPushNotificationService ?? throw new InvalidOperationException("Factory not initialized. Call EnsureStartedAsync first.");

    protected IntegrationTestBase(PostgresContainerFixture postgres)
    {
        _postgres = postgres;
    }

    public Task InitializeAsync()
    {
        return Task.CompletedTask;
    }

    public Task DisposeAsync()
    {
        Client?.Dispose();
        Factory?.Dispose();
        return Task.CompletedTask;
    }

    protected Task EnsureStartedAsync()
    {
        Skip.If(!_postgres.IsAvailable, _postgres.UnavailableReason ?? "Docker unavailable.");

        if (Factory is null || Client is null)
        {
            Factory = new EduriamApiFactory(_postgres.ConnectionString);
            Client = Factory.CreateClient();
        }

        EmailService.Clear();
        PushNotificationService.Clear();
        return Task.CompletedTask;
    }

    protected static string EncodeIdentityTokenForUrl(string token)
        => WebEncoders.Base64UrlEncode(System.Text.Encoding.UTF8.GetBytes(token));

    protected async Task<(int userId, AuthResponseModel auth)> SignUpAndConfirmAsync(string email, string password, string name)
    {
        await EnsureStartedAsync();

        // Arrange
        var signupModel = new RegisterUserModel { Email = email, Password = password, Name = name };

        // Act
        var signupResp = await Client!.PostAsJsonAsync(TestRoutes.ApiAuth.SignUp, signupModel);

        // Assert
        signupResp.IsSuccessStatusCode.Should().BeTrue(await signupResp.Content.ReadAsStringAsync());

        var registrationEmail = EmailService.LastRegistrationEmail;
        registrationEmail.Should().NotBeNull();

        var confirmModel = new RegistrationConfirmModel
        {
            UserId = registrationEmail!.UserId,
            ConfirmationToken = EncodeIdentityTokenForUrl(registrationEmail.ConfirmationToken)
        };

        var confirmResp = await Client!.PostAsJsonAsync(TestRoutes.ApiAuth.SignUpConfirm, confirmModel);
        confirmResp.IsSuccessStatusCode.Should().BeTrue(await confirmResp.Content.ReadAsStringAsync());

        var auth = await confirmResp.Content.ReadFromJsonAsync<AuthResponseModel>();
        auth.Should().NotBeNull();
        auth!.AccessToken.Should().NotBeNullOrWhiteSpace();
        auth.RefreshToken.Should().NotBeNullOrWhiteSpace();

        return (registrationEmail.UserId, auth);
    }

    protected void SetBearerToken(string accessToken)
    {
        Client!.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
    }

    protected void ClearBearerToken()
    {
        Client!.DefaultRequestHeaders.Authorization = null;
    }

    protected AsyncServiceScope CreateScope()
        => Factory!.Services.CreateAsyncScope();

    protected async Task WithDbContextAsync(Func<AppDbContext, Task> action)
    {
        await using var scope = CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await action(dbContext);
    }

    protected async Task<T> WithDbContextAsync<T>(Func<AppDbContext, Task<T>> action)
    {
        await using var scope = CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return await action(dbContext);
    }
}
