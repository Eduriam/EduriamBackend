using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UsersController(IUserService userService, IStudySessionService studySessionService,
    ICurrentUserContext currentUserContext) : BaseApiController
{
    // OLD ENDPOINTS - NEED TO BE REVIEWED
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
    public async Task<IActionResult> ChangeSettings(ChangeUserSettingsModel model)
    {
        return Ok(await userService.ChangeSettingsAsync(model));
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

    [HttpGet("me")]
    public async Task<IActionResult> GetUser()
    {
        var userId = currentUserContext.UserId;
        return Ok(await userService.GetUserAsync(userId));
    }

    [HttpPost("me/account-setup")]
    public async Task<IActionResult> AccountSetup(AccountSetupModel model)
    {
        var userId = currentUserContext.UserId;
        await userService.SetUpAccountAsync(userId, model);
        return Ok();
    }
}
