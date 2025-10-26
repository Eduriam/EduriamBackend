using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UserAuthController(IUserAuthService userService) : BaseApiController
{
    [AllowAnonymous]
    [HttpPost("signup")]
    public async Task<ActionResult> RegisterUser(CreateUserModel user)
    {
        await userService.RegisterUserAsync(user);
        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("signup-confirmation")]
    public async Task<ActionResult> ConfirmRegistration(RegistrationConfirmModel registrationConfirm)
    {
        await userService.ConfirmRegistrationAsync(registrationConfirm);
        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<AuthUserRespModel>> LoginUser(LoginUserModel user)
        => Ok(await userService.LoginUserAsync(user));

    [AllowAnonymous]
    [HttpPost("forgotten-password")]
    public async Task<ActionResult> ResetPassword(ResetPasswordModel emailModel)
    {
        await userService.SendForgottenPasswordAsync(emailModel);
        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("reset-password")]
    public async Task<ActionResult> ChangePassword(ChangePasswordModel changePassword)
    {
        await userService.ChangePasswordAsync(changePassword);
        return Ok();
    }

    [HttpPost("change-email")]
    public async Task<ActionResult> ChangeEmail(ChangeEmailModel changeEmailModel)
    {
        await userService.ChangeEmailAsync(changeEmailModel);
        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("change-email-confirmation")]
    public async Task<ActionResult> ChangeEmailConfirm(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        await userService.ChangeEmailConfirmAsync(changeEmailConfirmModel);
        return Ok();
    }

    [AllowAnonymous]
    [HttpPost("refresh-token")]
    public async Task<ActionResult<RefreshTokenRespModel>> RefreshToken(RefreshTokenModel tokenModel)
        => Ok(await userService.RefreshTokenAsync(tokenModel.Token));
}