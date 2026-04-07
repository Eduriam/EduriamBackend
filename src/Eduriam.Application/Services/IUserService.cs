using Eduriam.Application.Models.Users;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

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
    Task<GetUserSettingsModel> ChangeSettingsAsync(ChangeUserSettingsPatchModel patch);
    Task<PagedResult<GetUserSimpleModel>> GetUsersAsync(UserFilter filter);
    Task SetUpAccountAsync(int userId, AccountSetupModel model);
}
