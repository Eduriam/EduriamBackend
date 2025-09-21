using Eduriam.Application.Models.Users;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface IUserService
{
    Task FollowUser(string userId);
    Task UnfollowUser(string userId);
    Task<GetUserModel> GetUser();
    Task<IEnumerable<GetFollowerModel>> GetFollowing(string userId);
    Task<IEnumerable<GetFollowerModel>> GetFollowers(string userId);
    GetUserSettingsModel GetSettings();
    GetUserSettingsModel ChangeSettings(ChangeUserSettingsModel changeSettingsModel);
    Task<IEnumerable<GetUserBriefModel>> GetUsers(UserFilter filter);
    Task<GetUserPublicModel> GetUserPublicData(string userId);
    void AccountSetup(AccountSetupModel accountSetupModel);
}