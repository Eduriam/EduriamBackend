using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UserAuthController(IUserAuthService userService) : BaseApiController
{
    [HttpPost("signup")]
    public async Task<ActionResult<AuthUserRespModel>> RegisterUser(CreateUserModel user)
    {
        var resp = await userService.RegisterUserAsync(user);
        return Ok(resp);
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthUserRespModel>> LoginUser(LoginUserModel user)
    {
        var resp = await userService.LoginUserAsync(user);
        return Ok(resp);
    }

    [HttpPost("reset-password")]
    public async Task<ActionResult> ResetPassword(ResetPasswordModel emailModel)
    {
        await userService.ResetPasswordTokenAsync(emailModel);
        return Ok();
    }

    [HttpPost("change-password")]
    public async Task<ActionResult> ChangePassword(ChangePasswordModel changePassword)
    {
        await userService.ChangePasswordAsync(changePassword);
        return Ok();
    }

    [HttpPost("change-email"), Authorize]
    public async Task<ActionResult> ChangeEmail(ChangeEmailModel changeEmailModel)
    {
        await userService.ChangeEmailAsync(changeEmailModel);
        return Ok();
    }

    [HttpPost("change-email-confirm")]
    public async Task<ActionResult> ChangeEmailConfirm(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        await userService.ChangeEmailConfirmAsync(changeEmailConfirmModel);
        return Ok();
    }

    [HttpPost("refresh-token")]
    public async Task<ActionResult<RefreshTokenRespModel>> RefreshToken(RefreshTokenModel tokenModel)
    {
        return Ok(await userService.RefreshTokenAsync(tokenModel.Token));
    }
}