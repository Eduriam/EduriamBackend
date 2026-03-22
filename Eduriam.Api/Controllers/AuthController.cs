using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class AuthController(IAuthService userService) : BaseApiController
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
}
