using Eduriam.Application.Models.Users;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts;

public interface IUserService
{
    Task FollowUser(int userId);
    Task UnfollowUser(int userId);
    Task<GetUserModel> GetUser();
    Task<IEnumerable<GetFollowerModel>> GetFollowing(int userId);
    Task<IEnumerable<GetFollowerModel>> GetFollowers(int userId);
    GetUserSettingsModel GetSettings();
    Task<GetUserSettingsModel> ChangeSettings(ChangeUserSettingsModel changeSettingsModel);
    Task<IEnumerable<GetUserBriefModel>> GetUsers(UserFilter filter);
    Task<GetUserPublicModel> GetUserPublicData(int userId);
    Task AccountSetup(AccountSetupModel accountSetupModel);
}