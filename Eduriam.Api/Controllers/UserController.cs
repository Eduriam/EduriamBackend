using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Api.Models;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UserController(IUserService userService) : BaseApiController
{
    [HttpGet("me")]
    public async Task<ActionResult<GetUserModel>> GetUser()
    {
        return Ok(await userService.GetUserAsync());
    }

    [HttpPut("me/following/{userId}")]
    public async Task<ActionResult> FollowUser(int userId)
    {
        await userService.FollowUserAsync(userId);
        return NoContent();
    }

    [HttpDelete("me/following/{userId}")]
    public async Task<ActionResult> UnfollowUser(int userId)
    {
        await userService.UnfollowUserAsync(userId);
        return NoContent();
    }

    [HttpGet("{userId}/following")]
    public async Task<ActionResult<IEnumerable<GetFollowerModel>>> GetFollowing(int userId)
    {
        return Ok(await userService.GetFollowingAsync(userId));
    }

    [HttpGet("{userId}/followers")]
    public async Task<ActionResult<IEnumerable<GetFollowerModel>>> GetFollowers(int userId)
    {
        return Ok(await userService.GetFollowersAsync(userId));
    }

    [HttpGet("me/settings")]
    public ActionResult<GetUserSettingsModel> GetSettings()
    {
        return Ok(userService.GetSettings());
    }

    [HttpPatch("me/settings")]
    public async Task<ActionResult<GetUserSettingsModel>> ChangeSettings(ChangeUserSettingsModel changeSettingsModel)
    {
        return Ok(await userService.ChangeSettingsAsync(changeSettingsModel));
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(ApiResponse<IReadOnlyList<GetUserBriefModel>>))]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<GetUserBriefModel>>>> GetUsers([FromQuery] UserFilter filter)
    {
        var result = await userService.GetUsersAsync(filter);
        return Collection(result);
    }

    [HttpGet("{userId}")]
    public async Task<ActionResult<GetUserPublicModel>> GetUserPublic(int userId)
    {
        return Ok(await userService.GetUserPublicDataAsync(userId));
    }

    [HttpPost("me/account-setup")]
    public async Task<ActionResult> AccountSetup(AccountSetupModel accountSetupModel)
    {
        await userService.AccountSetupAsync(accountSetupModel);
        return Ok();
    }
}
