using Eduriam.Application.Models.Users;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.JsonPatch;

namespace Eduriam.Application.Services;

public interface IUserService
{
    Task FollowUserAsync(int userId);
    Task UnfollowUserAsync(int userId);
    Task<GetUserModel> GetUserAsync(int userId);
    Task<GetUserPublicProfileModel> GetUserPublicProfileAsync(int userId);
    Task<IEnumerable<GetFollowerModel>> GetFollowingAsync(int userId);
    Task<IEnumerable<GetFollowerModel>> GetFollowersAsync(int userId);
    Task<GetUserSettingsModel> GetSettingsAsync();
    Task<GetUserSettingsModel> ChangeSettingsAsync(JsonPatchDocument<ChangeUserSettingsModel> patchDoc);
    Task ChangeUserCourseAsync(int courseId, JsonPatchDocument<ChangeUserCourseModel> patchDoc);
    Task<PagedResult<GetUserSimpleModel>> GetUsersAsync(UserFilter filter);
    Task SetUpAccountAsync(int userId, AccountSetupModel model);
    Task EnrollInCourseAsync(int courseId);
    Task UnenrollFromCourseAsync(int courseId);
    Task<IReadOnlyList<GetUserCourseModel>> GetUserCoursesAsync();
}
