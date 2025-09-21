using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

[ApiController]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpGet, Authorize]
    [Route("user")]
    public async Task<ActionResult<GetUserModel>> GetUser()
    {
        return Ok(await _userService.GetUser());
    }

    [HttpPut, Authorize]
    [Route("user/following/{userId}")]
    public async Task<ActionResult> FollowUser(string userId)
    {
        await _userService.FollowUser(userId);
        return NoContent();
    }

    [HttpDelete, Authorize]
    [Route("user/following/{userId}")]
    public async Task<ActionResult> UnfollowUser(string userId)
    {
        await _userService.UnfollowUser(userId);
        return NoContent();
    }

    [HttpGet, Authorize]
    [Route("users/{userId}/following")]
    public async Task<ActionResult<IEnumerable<GetFollowerModel>>> GetFollowing(string userId)
    {
        return Ok(await _userService.GetFollowing(userId));
    }

    [HttpGet, Authorize]
    [Route("users/{userId}/followers")]
    public async Task<ActionResult<IEnumerable<GetFollowerModel>>> GetFollowers(string userId)
    {
        return Ok(await _userService.GetFollowers(userId));
    }

    [HttpGet, Authorize]
    [Route("user/settings")]
    public ActionResult<GetUserSettingsModel> GetSettings()
    {
        return Ok(_userService.GetSettings());
    }

    [HttpPatch, Authorize]
    [Route("user/settings")]
    public ActionResult<GetUserSettingsModel> ChangeSettings(ChangeUserSettingsModel changeSettingsModel)
    {
        return Ok(_userService.ChangeSettings(changeSettingsModel));
    }

    [HttpGet, Authorize]
    [Route("users")]
    public async Task<ActionResult<IEnumerable<GetUserBriefModel>>> GetUsers([FromQuery] UserFilter filter)
    {
        return Ok(await _userService.GetUsers(filter));
    }

    [HttpGet, Authorize]
    [Route("users/{userId}")]
    public async Task<ActionResult<GetUserPublicModel>> GetUserPublic(string userId)
    {
        return Ok(await _userService.GetUserPublicData(userId));
    }

    [HttpPost, Authorize]
    [Route("user/account-setup")]
    public ActionResult AccountSetup(AccountSetupModel accountSetupModel)
    {
        _userService.AccountSetup(accountSetupModel);
        return Ok();
    }
}
