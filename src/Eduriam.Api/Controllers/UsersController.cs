using Eduriam.Application.Models.Leaderboards;
using Eduriam.Application.Models.Achievements;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Feed;
using Eduriam.Application.Models.Notices;
using Eduriam.Application.Models.Shop;
using Eduriam.Application.Models.StudyPlan;
using Eduriam.Application.Models.StudySessions;
using Eduriam.Application.Models.Subscriptions;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Application.Services;
using Eduriam.Data.Enums;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Mvc;

namespace Eduriam.Api.Controllers;

public class UsersController(IUserService userService, IStudySessionService studySessionService,
    IStudyPlanService studyPlanService, ICourseService courseService, IUserChestService userChestService,
    IAchievementService achievementService, IShopService shopService, INoticeService noticeService,
    IFeedService feedService, ISubscriptionService subscriptionService, IProductService productService,
    IDeviceTokenService deviceTokenService, ILeagueLeaderboardService leagueLeaderboardService,
    ICurrentUserContext currentUserContext)
    : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<GetUserSimpleModel>>> GetUsers([FromQuery] UserFilter filter)
    {
        var result = await userService.GetUsersAsync(filter);
        return Collection(result);
    }

    [HttpGet("me/settings")]
    public async Task<ActionResult<GetUserSettingsModel>> GetSettings()
        => Single(await userService.GetSettingsAsync());

    [HttpPatch("me/settings")]
    public async Task<ActionResult<GetUserSettingsModel>> ChangeSettings(
        [FromBody] ChangeUserSettingsPatchModel patch)
        => Single(await userService.ChangeSettingsAsync(patch));

    [HttpPost("me/study-sessions")]
    public async Task<ActionResult<StudySessionModel>> CreateStudySession(StudySessionCreateModel model)
        => Single(await studySessionService.CreateStudySessionAsync(model));

    [HttpPost("me/study-sessions/{sessionId:guid}/results")]
    public async Task<IActionResult> PostStudySessionResults(Guid sessionId, StudySessionResultCreateModel model)
    {
        await studySessionService.SubmitStudySessionResultsAsync(sessionId, model);
        return NoContent();
    }

    [HttpPost("me/devices")]
    public async Task<IActionResult> RegisterDevice(RegisterDeviceTokenModel model)
    {
        await deviceTokenService.RegisterAsync(model);
        return NoContent();
    }

    [HttpDelete("me/devices")]
    public async Task<IActionResult> UnregisterDevice(RegisterDeviceTokenModel model)
    {
        await deviceTokenService.UnregisterAsync(model);
        return NoContent();
    }

    [HttpGet("me/study-plan")]
    public async Task<ActionResult<StudyPlanOverviewModel>> GetStudyPlan()
        => Single(await studyPlanService.GetOverviewAsync());

    [HttpGet("me/achievements")]
    public async Task<ActionResult<IReadOnlyList<UserAchievementModel>>> GetMyAchievements()
        => Collection(await achievementService.GetMyAchievementsAsync());

    [HttpGet("me/notices")]
    public async Task<ActionResult<PagedResult<NoticeModel>>> GetMyNotices([FromQuery] PaginationFilter filter)
        => Collection(await noticeService.GetMyNoticesAsync(filter));

    [HttpDelete("me/notices/{noticeId:int}")]
    public async Task<IActionResult> DismissMyNotice(int noticeId)
    {
        await noticeService.DismissNoticeAsync(noticeId);
        return NoContent();
    }

    [HttpGet("me/feed")]
    public async Task<ActionResult<PagedResult<FeedItemResponseModel>>> GetMyFeed(
        [FromQuery] PaginationFilter filter)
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
    public async Task<ActionResult<IReadOnlyList<UserOwnedShopItemModel>>> GetMyShopItems()
        => Collection(await shopService.GetMyShopItemsAsync());

    [HttpGet("me/subscriptions/current")]
    public async Task<ActionResult<GetSubscriptionModel>> GetMyCurrentSubscription()
        => Single(await subscriptionService.GetSubscriptionAsync());

    [HttpPost("me/subscriptions/current/cancellation")]
    public async Task<ActionResult<GetSubscriptionModel>> CancelMyCurrentSubscription(CancelSubscriptionModel model)
        => Single(await subscriptionService.CancelSubscriptionAsync(model));

    [HttpPost("me/subscriptions")]
    public async Task<ActionResult<CreateSubscriptionRespModel>> StartMySubscription()
        => Single(await subscriptionService.StartSubscriptionAsync());

    [HttpPost("me/subscriptions/trial")]
    public async Task<ActionResult<CreateSubscriptionRespModel>> StartMySubscriptionTrial()
        => Single(await subscriptionService.StartTrialAsync());

    [HttpPost("me/shop-items/{shopItemId:int}")]
    public async Task<IActionResult> PurchaseMyShopItem(int shopItemId)
    {
        await shopService.PurchaseAsync(shopItemId);
        return NoContent();
    }

    [HttpGet("me")]
    public async Task<ActionResult<GetUserModel>> GetUser()
    {
        var userId = currentUserContext.UserId;
        return Single(await userService.GetUserAsync(userId));
    }

    [HttpGet("me/leaderboard")]
    public async Task<ActionResult<UserLeaderboardModel?>> GetMyLeaderboard()
        => Single(await leagueLeaderboardService.GetMyLeaderboardAsync());

    [HttpPost("me/account-setup")]
    public async Task<IActionResult> AccountSetup(AccountSetupModel model)
    {
        var userId = currentUserContext.UserId;
        await userService.SetUpAccountAsync(userId, model);
        return NoContent();
    }

    [HttpGet("{userId:int}")]
    public async Task<ActionResult<GetUserPublicProfileModel>> GetUserPublicProfile(int userId)
        => Single(await userService.GetUserPublicProfileAsync(userId));

    [HttpGet("{userId:int}/following")]
    public async Task<ActionResult<IReadOnlyList<GetFollowerModel>>> GetFollowing(int userId)
        => Collection(await userService.GetFollowingAsync(userId));

    [HttpGet("me/following")]
    public async Task<ActionResult<IReadOnlyList<GetFollowerModel>>> GetFollowing()
        => Collection(await userService.GetFollowingAsync(currentUserContext.UserId));

    [HttpGet("{userId:int}/followers")]
    public async Task<ActionResult<IReadOnlyList<GetFollowerModel>>> GetFollowers(int userId)
        => Collection(await userService.GetFollowersAsync(userId));

    [HttpGet("me/followers")]
    public async Task<ActionResult<IReadOnlyList<GetFollowerModel>>> GetFollowers()
        => Collection(await userService.GetFollowersAsync(currentUserContext.UserId));

    [HttpGet("me/products")]
    public async Task<ActionResult<IReadOnlyList<ProductBaseModel>>> GetUserProducts()
        => Collection(await productService.GetMyProductsAsync());

    [HttpGet("me/products/recommended")]
    public async Task<ActionResult<PagedResult<ProductBaseModel>>> GetRecommendedCourses([FromQuery] PaginationFilter filter)
    {
        var result = await courseService.GetRecommendedProductsAsync(filter);
        return Collection(result);
    }

    [HttpPut("me/products/{productId:int}")]
    public async Task<IActionResult> EnrollInProduct(int productId)
    {
        await productService.EnrollMeInProductAsync(productId);
        return NoContent();
    }

    [HttpDelete("me/products/{productId:int}")]
    public async Task<IActionResult> UnenrollFromProduct(int productId)
    {
        await productService.UnenrollMeFromProductAsync(productId);
        return NoContent();
    }

    [HttpPatch("me/products/{productId:int}")]
    public async Task<IActionResult> ChangeUserProduct(int productId, [FromBody] ChangeUserCoursePatchModel patch)
    {
        await productService.ChangeMyProductAsync(productId, patch);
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
