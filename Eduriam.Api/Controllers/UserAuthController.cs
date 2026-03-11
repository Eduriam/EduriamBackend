using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UserAuthController(IUserAuthService userService) : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<IActionResult> SignUpUser(RegisterUserModel user)
    {
        await userService.SignUpUserAsync(user);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("signup-confirmation")]
    public async Task<IActionResult> ConfirmRegistration(RegistrationConfirmModel registrationConfirm)
    {
        await userService.ConfirmRegistrationAsync(registrationConfirm);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("signin")]
    public async Task<IActionResult> SignInUser(LoginUserModel user)
        => Ok(await userService.SignInUserAsync(user));

    [AllowAnonymous]
    [HttpPost("forgotten-password")]
    public async Task<IActionResult> ResetPassword(ResetPasswordModel emailModel)
    {
        await userService.SendForgottenPasswordAsync(emailModel);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordModel changePassword)
    {
        await userService.ChangePasswordAsync(changePassword);
        return NoContent();
    }

    [HttpPost("change-email")]
    public async Task<IActionResult> ChangeEmail(ChangeEmailModel changeEmailModel)
    {
        await userService.ChangeEmailAsync(changeEmailModel);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("change-email-confirmation")]
    public async Task<IActionResult> ChangeEmailConfirm(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        await userService.ChangeEmailConfirmAsync(changeEmailConfirmModel);
        return NoContent();
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(RefreshTokenModel tokenModel)
        => Ok(await userService.RefreshTokenAsync(tokenModel.Token));
}
