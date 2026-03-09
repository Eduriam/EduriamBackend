using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UsersController(IUserService userService, IStudySessionService studySessionService) : BaseApiController
{
    // OLD ENDPOINTS - NEED TO BE REVIEWED
    [HttpGet("me")]
    public async Task<IActionResult> GetUser()
    {
        return Ok(await userService.GetUserAsync());
    }

    [HttpPut("me/following/{userId}")]
    public async Task<IActionResult> FollowUser(int userId)
    {
        await userService.FollowUserAsync(userId);
        return NoContent();
    }

    [HttpDelete("me/following/{userId}")]
    public async Task<IActionResult> UnfollowUser(int userId)
    {
        await userService.UnfollowUserAsync(userId);
        return NoContent();
    }

    [HttpGet("{userId}/following")]
    public async Task<IActionResult> GetFollowing(int userId)
    {
        return Ok(await userService.GetFollowingAsync(userId));
    }

    [HttpGet("{userId}/followers")]
    public async Task<IActionResult> GetFollowers(int userId)
    {
        return Ok(await userService.GetFollowersAsync(userId));
    }

    [HttpGet("me/settings")]
    public IActionResult GetSettings()
    {
        return Ok(userService.GetSettings());
    }

    [HttpPatch("me/settings")]
    public async Task<IActionResult> ChangeSettings(ChangeUserSettingsModel changeSettingsModel)
    {
        return Ok(await userService.ChangeSettingsAsync(changeSettingsModel));
    }

    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] UserFilter filter)
    {
        var result = await userService.GetUsersAsync(filter);
        return Collection(result);
    }

    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUserPublic(int userId)
    {
        return Ok(await userService.GetUserPublicDataAsync(userId));
    }

    [HttpPost("me/account-setup")]
    public async Task<IActionResult> AccountSetup(AccountSetupModel accountSetupModel)
    {
        await userService.AccountSetupAsync(accountSetupModel);
        return Ok();
    }

    // END: OLD ENDPOINTS - NEED TO BE REVIEWED

    [HttpPost("me/study-session")]
    public async Task<IActionResult> CreateStudySession(StudySessionCreateModel model)
        => Ok(await studySessionService.CreateStudySessionAsync(model));

    [HttpPost("me/study-sessions/{sessionId}/results")]
    public async Task<IActionResult> PostStudySessionResults(Guid sessionId, StudySessionResultCreateModel model)
    {
        await studySessionService.SubmitStudySessionResultsAsync(sessionId, model);
        return NoContent();
    }
}
