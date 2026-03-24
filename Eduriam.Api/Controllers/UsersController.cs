using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UsersController(IUserService userService, IStudySessionService studySessionService,
    ICurrentUserContext currentUserContext) : BaseApiController
{
    [Obsolete("Not revised")]
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] UserFilter filter)
    {
        var result = await userService.GetUsersAsync(filter);
        return Collection(result);
    }

    [Obsolete("Not revised")]
    [HttpGet("{userId}")]
    public async Task<IActionResult> GetUserPublic(int userId)
    {
        return Ok(await userService.GetUserPublicDataAsync(userId));
    }

    [HttpGet("me/settings")]
    public async Task<IActionResult> GetSettings()
    {
        return Ok(await userService.GetSettingsAsync());
    }

    [HttpPatch("me/settings")]
    public async Task<IActionResult> ChangeSettings([FromBody] JsonPatchDocument<ChangeUserSettingsModel> patchDoc)
    {
        return Ok(await userService.ChangeSettingsAsync(patchDoc));
    }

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

    [HttpGet("{userId}/following")]
    public async Task<IActionResult> GetFollowing(int userId)
    {
        return Ok(await userService.GetFollowingAsync(userId));
    }

    [HttpGet("me/following")]
    public async Task<IActionResult> GetFollowing()
    {
        return Ok(await userService.GetFollowingAsync(currentUserContext.UserId));
    }

    [HttpGet("{userId}/followers")]
    public async Task<IActionResult> GetFollowers(int userId)
    {
        return Ok(await userService.GetFollowersAsync(userId));
    }

    [HttpGet("me/followers")]
    public async Task<IActionResult> GetFollowers()
    {
        return Ok(await userService.GetFollowersAsync(currentUserContext.UserId));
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
}
