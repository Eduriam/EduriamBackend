using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Options;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace Eduriam.Api.Controllers;

public class AuthController(IAuthService userService, IGoogleAuthService googleAuthService,
    IOptions<FrontendOptions> frontendOptions) : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<AuthResponseModel> SignUpUser(RegisterUserModel model)
        => await userService.SignUpUserAsync(model);

    [AllowAnonymous]
    [HttpPost("signup-confirm")]
    public async Task<AuthResponseModel> ConfirmRegistration(RegistrationConfirmModel model)
        => await userService.ConfirmRegistrationAsync(model);

    [AllowAnonymous]
    [HttpPost("signup-resend-confirmation")]
    public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationModel model)
    {
        await userService.ResendEmailConfirmationAsync(model);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("signin")]
    public async Task<AuthResponseModel> SignInUser(LoginUserModel model)
        => await userService.SignInUserAsync(model);

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordModel model)
    {
        await userService.ResetPasswordAsync(model);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("reset-password-confirm")]
    public async Task<IActionResult> ChangePassword(ChangePasswordModel model)
    {
        await userService.ChangePasswordAsync(model);
        return NoContent();
    }

    [HttpPost("change-email")]
    public async Task<IActionResult> ChangeEmail(ChangeEmailModel model)
    {
        await userService.ChangeEmailAsync(model);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("change-email-confirm")]
    public async Task<IActionResult> ChangeEmailConfirm(ChangeEmailConfirmModel model)
    {
        await userService.ChangeEmailConfirmAsync(model);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<RefreshTokenRespModel> RefreshToken(RefreshTokenModel model)
        => await userService.RefreshTokenAsync(model.RefreshToken);

    [AllowAnonymous]
    [HttpGet("external/google/login")]
    public async Task<GoogleAuthUrlResponseModel> GetGoogleAuthorizationUrl()
        => await googleAuthService.GetAuthorizationUrlAsync();

    [AllowAnonymous]
    [HttpGet("external/google/callback")]
    public async Task<IActionResult> GoogleCallback([FromQuery] GoogleCallbackModel model)
    {
        var frontend = frontendOptions.Value;

        if (!string.IsNullOrEmpty(model.Error))
        {
            return Redirect(BuildLoginCallbackErrorUri(frontend, model.Error));
        }

        if (string.IsNullOrEmpty(model.Code) || string.IsNullOrEmpty(model.State))
            return BadRequest();

        var authCode = await googleAuthService.HandleCallbackAsync(model.Code, model.State);

        return Redirect(BuildLoginCallbackSuccessUri(frontend, authCode));
    }

    [AllowAnonymous]
    [HttpPost("external/google/token")]
    public async Task<AuthResponseModel> ExchangeGoogleAuthCode(AuthCodeExchangeModel model)
        => await googleAuthService.ExchangeAuthCodeAsync(model.Code);

    private static string BuildLoginCallbackSuccessUri(FrontendOptions frontend, string authCode)
        => new UriBuilder(frontend.BaseUrl)
        {
            Path = frontend.LoginCallbackPath,
            Query = $"code={Uri.EscapeDataString(authCode)}"
        }.ToString();

    private static string BuildLoginCallbackErrorUri(FrontendOptions frontend, string error)
        => new UriBuilder(frontend.BaseUrl)
        {
            Path = frontend.LoginCallbackPath,
            Fragment = $"error={Uri.EscapeDataString(error)}"
        }.ToString();
}
