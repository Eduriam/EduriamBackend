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
    public async Task<IActionResult> SignUpUser(RegisterUserModel model)
    {
        await userService.SignUpUserAsync(model);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("signup-confirm")]
    public async Task<IActionResult> ConfirmRegistration(RegistrationConfirmModel model)
    {
        await userService.ConfirmRegistrationAsync(model);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("signin")]
    public async Task<IActionResult> SignInUser(LoginUserModel model)
        => Ok(await userService.SignInUserAsync(model));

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
    public async Task<IActionResult> RefreshToken(RefreshTokenModel model)
        => Ok(await userService.RefreshTokenAsync(model.Token));

    [AllowAnonymous]
    [HttpGet("external/google/login")]
    public async Task<IActionResult> GetGoogleAuthorizationUrl()
    {
        var result = await googleAuthService.GetAuthorizationUrlAsync();
        return Single(result);
    }

    [AllowAnonymous]
    [HttpGet("external/google/callback")]
    public async Task<IActionResult> GoogleCallback([FromQuery] GoogleCallbackModel model)
    {
        var frontend = frontendOptions.Value;

        if (!string.IsNullOrEmpty(model.Error))
        {
            var errorUri = new UriBuilder(frontend.BaseUrl)
            {
                Path = frontend.LoginCallbackPath,
                Fragment = $"error={Uri.EscapeDataString(model.Error)}"
            };
            return Redirect(errorUri.ToString());
        }

        if (string.IsNullOrEmpty(model.Code) || string.IsNullOrEmpty(model.State))
            return BadRequest();

        var authCode = await googleAuthService.HandleCallbackAsync(model.Code, model.State);

        var uri = new UriBuilder(frontend.BaseUrl)
        {
            Path = frontend.LoginCallbackPath,
            Query = $"code={Uri.EscapeDataString(authCode)}"
        };

        return Redirect(uri.ToString());
    }

    [AllowAnonymous]
    [HttpPost("external/google/token")]
    public async Task<IActionResult> ExchangeGoogleAuthCode(AuthCodeExchangeModel model)
    {
        var result = await googleAuthService.ExchangeAuthCodeAsync(model.Code);
        return Single(result);
    }
}
