using Eduriam.Application.Models.Feed;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Models.Subscriptions;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services;
using Eduriam.Data.Enums;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UsersController(IUserService userService, IStudySessionService studySessionService,
    IStudyPlanService studyPlanService, ICourseService courseService, IUserChestService userChestService,
    IAchievementService achievementService, IShopService shopService, INoticeService noticeService,
    IFeedService feedService, ISubscriptionService subscriptionService, ICurrentUserContext currentUserContext)
    : BaseApiController
{
    [HttpGet]
    public async Task<IActionResult> GetUsers([FromQuery] UserFilter filter)
    {
        var result = await userService.GetUsersAsync(filter);
        return Collection(result);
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

    [HttpPost("me/study-sessions")]
    public async Task<IActionResult> CreateStudySession(StudySessionCreateModel model)
        => Ok(await studySessionService.CreateStudySessionAsync(model));

    [HttpPost("me/study-sessions/{sessionId:guid}/results")]
    public async Task<IActionResult> PostStudySessionResults(Guid sessionId, StudySessionResultCreateModel model)
    {
        await studySessionService.SubmitStudySessionResultsAsync(sessionId, model);
        return NoContent();
    }

    [HttpGet("me/study-plan")]
    public async Task<IActionResult> GetStudyPlan()
        => Ok(await studyPlanService.GetOverviewAsync());

    [HttpGet("me/achievements")]
    public async Task<IActionResult> GetMyAchievements()
        => Collection(await achievementService.GetMyAchievementsAsync());

    [HttpGet("me/notices")]
    public async Task<IActionResult> GetMyNotices([FromQuery] PaginationFilter filter)
        => Collection(await noticeService.GetMyNoticesAsync(filter));

    [HttpDelete("me/notices/{noticeId:int}")]
    public async Task<IActionResult> DismissMyNotice(int noticeId)
    {
        await noticeService.DismissNoticeAsync(noticeId);
        return NoContent();
    }

    [HttpGet("me/feed")]
    public async Task<IActionResult> GetMyFeed([FromQuery] PaginationFilter filter)
        => Collection(await feedService.GetMyFeedAsync(filter));

    [HttpPut("me/feed/{feedItemId:int}/reactions/{reactionId:int}")]
    public async Task<IActionResult> PutFeedReaction([FromRoute] FeedReactionPathModel path)
    {
        await feedService.SetReactionAsync(path.FeedItemId, (FeedReactionType)path.ReactionId);
        return NoContent();
    }

    [HttpDelete("me/feed/{feedItemId:int}/reactions/{reactionId:int}")]
    public async Task<IActionResult> DeleteFeedReaction([FromRoute] FeedReactionPathModel path)
    {
        await feedService.ClearReactionAsync(path.FeedItemId, (FeedReactionType)path.ReactionId);
        return NoContent();
    }

    [HttpPost("me/feed/mark-seen")]
    public async Task<IActionResult> MarkFeedSeen(MarkFeedSeenModel model)
    {
        await feedService.MarkSeenAsync(model.FeedItemIds);
        return NoContent();
    }

    [HttpGet("me/shop-items")]
    public async Task<IActionResult> GetMyShopItems()
        => Collection(await shopService.GetMyShopItemsAsync());

    [HttpGet("me/subscriptions/current")]
    public async Task<IActionResult> GetMyCurrentSubscription()
        => Ok(await subscriptionService.GetSubscriptionAsync());

    [HttpPost("me/subscriptions/current/cancellation")]
    public async Task<IActionResult> CancelMyCurrentSubscription(CancelSubscriptionModel model)
        => Ok(await subscriptionService.CancelSubscriptionAsync(model));

    [HttpPost("me/subscriptions")]
    public async Task<IActionResult> StartMySubscription()
        => Ok(await subscriptionService.StartSubscriptionAsync());

    [HttpPost("me/subscriptions/trial")]
    public async Task<IActionResult> StartMySubscriptionTrial()
        => Ok(await subscriptionService.StartTrialAsync());

    [HttpPost("me/shop-items/{shopItemId:int}")]
    public async Task<IActionResult> PurchaseMyShopItem(int shopItemId)
    {
        await shopService.PurchaseAsync(shopItemId);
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
        return NoContent();
    }

    [HttpGet("{userId:int}")]
    public async Task<IActionResult> GetUserPublicProfile(int userId)
        => Ok(await userService.GetUserPublicProfileAsync(userId));

    [HttpGet("{userId:int}/following")]
    public async Task<IActionResult> GetFollowing(int userId)
    {
        return Ok(await userService.GetFollowingAsync(userId));
    }

    [HttpGet("me/following")]
    public async Task<IActionResult> GetFollowing()
    {
        return Ok(await userService.GetFollowingAsync(currentUserContext.UserId));
    }

    [HttpGet("{userId:int}/followers")]
    public async Task<IActionResult> GetFollowers(int userId)
    {
        return Ok(await userService.GetFollowersAsync(userId));
    }

    [HttpGet("me/followers")]
    public async Task<IActionResult> GetFollowers()
    {
        return Ok(await userService.GetFollowersAsync(currentUserContext.UserId));
    }

    [HttpGet("me/courses")]
    public async Task<IActionResult> GetUserCourses()
    {
        return Ok(await userService.GetUserCoursesAsync());
    }

    [HttpGet("me/courses/recommended")]
    public async Task<IActionResult> GetRecommendedCourses([FromQuery] PaginationFilter filter)
    {
        var result = await courseService.GetRecommendedCoursesAsync(filter);
        return Collection(result);
    }

    [HttpPut("me/courses/{courseId:int}")]
    public async Task<IActionResult> EnrollInCourse(int courseId)
    {
        await userService.EnrollInCourseAsync(courseId);
        return NoContent();
    }

    [HttpDelete("me/courses/{courseId:int}")]
    public async Task<IActionResult> UnenrollFromCourse(int courseId)
    {
        await userService.UnenrollFromCourseAsync(courseId);
        return NoContent();
    }

    [HttpPatch("me/courses/{courseId:int}")]
    public async Task<IActionResult> ChangeUserCourse(int courseId, [FromBody] JsonPatchDocument<ChangeUserCourseModel> patchDoc)
    {
        await userService.ChangeUserCourseAsync(courseId, patchDoc);
        return NoContent();
    }

    [HttpPut("me/following/{userId:int}")]
    public async Task<IActionResult> FollowUser(int userId)
    {
        await userService.FollowUserAsync(userId);
        return NoContent();
    }

    [HttpDelete("me/following/{userId:int}")]
    public async Task<IActionResult> UnfollowUser(int userId)
    {
        await userService.UnfollowUserAsync(userId);
        return NoContent();
    }

    [HttpPost("me/user-chests/{userChestId:int}/open")]
    public async Task<IActionResult> OpenUserChest(int userChestId)
    {
        await userChestService.OpenAsync(userChestId);
        return NoContent();
    }

    [HttpPut("me/user-chests/{userChestId:int}/double")]
    public async Task<IActionResult> DoubleUserChest(int userChestId)
    {
        await userChestService.DoubleAsync(userChestId);
        return NoContent();
    }
}
