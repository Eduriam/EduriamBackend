using Eduriam.Application.Models.Users;
using Eduriam.Data.Entities;
using Eduriam.Data.Filters;
using Eduriam.Data.Results;

namespace Eduriam.Application.Services;

public interface IUserService
{
    Task FollowUserAsync(int userId);
    Task UnfollowUserAsync(int userId);
    Task<GetUserModel> GetUserAsync(int userId);
    Task<IEnumerable<GetFollowerModel>> GetFollowingAsync(int userId);
    Task<IEnumerable<GetFollowerModel>> GetFollowersAsync(int userId);
    GetUserSettingsModel GetSettings();
    Task<GetUserSettingsModel> ChangeSettingsAsync(ChangeUserSettingsModel model);
    Task<PagedResult<GetUserBriefModel>> GetUsersAsync(UserFilter filter);
    Task<GetUserPublicModel> GetUserPublicDataAsync(int userId);
    Task SetUpAccountAsync(int userId, AccountSetupModel model);
}
