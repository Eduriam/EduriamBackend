using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[ApiController]
public class UserAuthController : ControllerBase
{
    private readonly ILogger<UserAuthController> _logger;
    private readonly IUserAuthService _userService;

    public UserAuthController(ILogger<UserAuthController> logger, IUserAuthService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    [HttpPost]
    [Route("signup")]
    public async Task<ActionResult<AuthUserRespModel>> RegisterUser(CreateUserModel user)
    {
        var resp = await _userService.RegisterUser(user);
        return Ok(resp);
    }

    [HttpPost]
    [Route("login")]
    public async Task<ActionResult<AuthUserRespModel>> LoginUser(LoginUserModel user)
    {
        var resp = await _userService.LoginUser(user);
        return Ok(resp);
    }

    [HttpPost]
    [Route("reset-password")]
    public async Task<ActionResult> ResetPassword(ResetPasswordModel emailModel)
    {
        await _userService.ResetPasswordToken(emailModel);
        return Ok();
    }

    [HttpPost]
    [Route("change-password")]
    public async Task<ActionResult> ChangePassword(ChangePasswordModel changePassword)
    {
        await _userService.ChangePassword(changePassword);
        return Ok();
    }

    [Authorize]
    [HttpPost]
    [Route("change-email")]
    public async Task<ActionResult> ChangeEmail(ChangeEmailModel changeEmailModel)
    {
        await _userService.ChangeEmail(changeEmailModel);
        return Ok();
    }

    [HttpPost]
    [Route("change-email-confirm")]
    public async Task<ActionResult> ChangeEmailConfirm(ChangeEmailConfirmModel changeEmailConfirmModel)
    {
        await _userService.ChangeEmailConfirm(changeEmailConfirmModel);
        return Ok();
    }

    [HttpPost]
    [Route("refresh-token")]
    public async Task<ActionResult<RefreshTokenRespModel>> RefreshToken(string token)
    {
        return Ok(await _userService.RefreshToken(token));
    }
}