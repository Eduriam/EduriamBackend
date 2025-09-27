using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UserController(IUserService userService) : BaseApiController
{
    [HttpGet("me"), Authorize]
    public async Task<ActionResult<GetUserModel>> GetUser()
    {
        return Ok(await userService.GetUserAsync());
    }

    [HttpPut("me/following/{userId}"), Authorize]
    public async Task<ActionResult> FollowUser(int userId)
    {
        await userService.FollowUserAsync(userId);
        return NoContent();
    }

    [HttpDelete("me/following/{userId}"), Authorize]
    public async Task<ActionResult> UnfollowUser(int userId)
    {
        await userService.UnfollowUserAsync(userId);
        return NoContent();
    }

    [HttpGet("{userId}/following"), Authorize]
    public async Task<ActionResult<IEnumerable<GetFollowerModel>>> GetFollowing(int userId)
    {
        return Ok(await userService.GetFollowingAsync(userId));
    }

    [HttpGet("{userId}/followers"), Authorize]
    public async Task<ActionResult<IEnumerable<GetFollowerModel>>> GetFollowers(int userId)
    {
        return Ok(await userService.GetFollowersAsync(userId));
    }

    [HttpGet("me/settings"), Authorize]
    public ActionResult<GetUserSettingsModel> GetSettings()
    {
        return Ok(userService.GetSettings());
    }

    [HttpPatch("me/settings"), Authorize]
    public async Task<ActionResult<GetUserSettingsModel>> ChangeSettings(ChangeUserSettingsModel changeSettingsModel)
    {
        return Ok(await userService.ChangeSettingsAsync(changeSettingsModel));
    }

    [HttpGet, Authorize]
    public async Task<ActionResult<IEnumerable<GetUserBriefModel>>> GetUsers([FromQuery] UserFilter filter)
    {
        return Ok(await userService.GetUsersAsync(filter));
    }

    [HttpGet("{userId}"), Authorize]
    public async Task<ActionResult<GetUserPublicModel>> GetUserPublic(int userId)
    {
        return Ok(await userService.GetUserPublicDataAsync(userId));
    }

    [HttpPost("me/account-setup"), Authorize]
    public async Task<ActionResult> AccountSetup(AccountSetupModel accountSetupModel)
    {
        await userService.AccountSetupAsync(accountSetupModel);
        return Ok();
    }
}
