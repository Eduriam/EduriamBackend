using System.Net;
using System.Net.Http.Json;
using Eduriam.Api.IntegrationTests.Infrastructure;
using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Api.Middlewares;
using FluentAssertions;

namespace Eduriam.Api.IntegrationTests.Controllers;

public sealed class AuthControllerTests(PostgresContainerFixture postgres) : IntegrationTestBase(postgres)
{
    [SkippableFact]
    public async Task SignUpConfirm_ThenSignIn_ReturnsTokens()
    {
        // Arrange
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var password = "Password_123";
        var name = "Test User";

        // Act
        await SignUpAndConfirmAsync(email, password, name);
        var signInResp = await Client!.PostAsJsonAsync("/api/auth/signin", new LoginUserModel { Email = email, Password = password });

        // Assert
        signInResp.IsSuccessStatusCode.Should().BeTrue();
        var auth = await signInResp.Content.ReadFromJsonAsync<AuthResponseModel>();
        auth.Should().NotBeNull();
        auth!.AccessToken.Should().NotBeNullOrWhiteSpace();
        auth.RefreshToken.Should().NotBeNullOrWhiteSpace();
    }

    [SkippableFact]
    public async Task RefreshToken_WhenValid_ReturnsNewRefreshToken_AndOldRefreshTokenBecomesInvalid()
    {
        // Arrange
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var password = "Password_123";
        var name = "Test User";

        var (_, auth) = await SignUpAndConfirmAsync(email, password, name);
        var oldRefreshToken = auth.RefreshToken;

        // Act
        var refreshResp = await Client!.PostAsJsonAsync("/api/auth/refresh-token", new RefreshTokenModel { RefreshToken = oldRefreshToken });
        var refreshAgainWithOldResp = await Client!.PostAsJsonAsync("/api/auth/refresh-token", new RefreshTokenModel { RefreshToken = oldRefreshToken });

        // Assert
        refreshResp.IsSuccessStatusCode.Should().BeTrue();

        var refreshed = await refreshResp.Content.ReadFromJsonAsync<RefreshTokenRespModel>();
        refreshed.Should().NotBeNull();
        refreshed!.AccessToken.Should().NotBeNullOrWhiteSpace();
        refreshed.RefreshToken.Should().NotBeNullOrWhiteSpace();
        refreshed.RefreshToken.Should().NotBe(oldRefreshToken);

        refreshAgainWithOldResp.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        var pd = await refreshAgainWithOldResp.Content.ReadFromJsonAsync<ApplicationProblemDetails>();
        pd.Should().NotBeNull();
        pd!.Status.Should().Be((int)HttpStatusCode.Unauthorized);
    }

    [SkippableFact]
    public async Task ResetPassword_ThenResetPasswordConfirm_AllowsSigningInWithNewPassword()
    {
        // Arrange
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var password = "Password_123";
        var name = "Test User";

        var (userId, _) = await SignUpAndConfirmAsync(email, password, name);
        var newPassword = "Password_456";

        // Act
        var resetResp = await Client!.PostAsJsonAsync("/api/auth/reset-password", new ResetPasswordModel { Email = email });
        var resetEmail = EmailService.LastForgottenPasswordEmail;
        resetEmail.Should().NotBeNull();

        var confirmResp = await Client!.PostAsJsonAsync("/api/auth/reset-password-confirm", new ChangePasswordModel
        {
            UserId = userId,
            Password = newPassword,
            ResetToken = EncodeIdentityTokenForUrl(resetEmail!.Token)
        });

        var signInResp = await Client!.PostAsJsonAsync("/api/auth/signin", new LoginUserModel { Email = email, Password = newPassword });

        // Assert
        resetResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        confirmResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        signInResp.IsSuccessStatusCode.Should().BeTrue();
        var auth = await signInResp.Content.ReadFromJsonAsync<AuthResponseModel>();
        auth.Should().NotBeNull();
        auth!.AccessToken.Should().NotBeNullOrWhiteSpace();
        auth.RefreshToken.Should().NotBeNullOrWhiteSpace();
    }

    [SkippableFact]
    public async Task ChangeEmail_ThenChangeEmailConfirm_AllowsSigningInWithNewEmail()
    {
        // Arrange
        var email = $"user_{Guid.NewGuid():N}@example.com";
        var password = "Password_123";
        var name = "Test User";

        var (userId, auth) = await SignUpAndConfirmAsync(email, password, name);
        SetBearerToken(auth.AccessToken);

        var newEmail = $"new_{Guid.NewGuid():N}@example.com";

        // Act
        var changeEmailResp = await Client!.PostAsJsonAsync("/api/auth/change-email", new ChangeEmailModel { NewEmail = newEmail });
        var emailChange = EmailService.LastChangeEmailEmail;

        var confirmResp = await Client!.PostAsJsonAsync("/api/auth/change-email-confirm", new ChangeEmailConfirmModel
        {
            UserId = userId,
            NewEmail = newEmail,
            Token = EncodeIdentityTokenForUrl(emailChange!.Token)
        });

        var signInResp = await Client!.PostAsJsonAsync("/api/auth/signin", new LoginUserModel { Email = newEmail, Password = password });

        // Assert
        changeEmailResp.StatusCode.Should().Be(HttpStatusCode.NoContent);
        emailChange.Should().NotBeNull();

        confirmResp.StatusCode.Should().Be(HttpStatusCode.NoContent);

        signInResp.IsSuccessStatusCode.Should().BeTrue();
        var resp = await signInResp.Content.ReadFromJsonAsync<AuthResponseModel>();
        resp.Should().NotBeNull();
        resp!.AccessToken.Should().NotBeNullOrWhiteSpace();
        resp.RefreshToken.Should().NotBeNullOrWhiteSpace();
    }
}

