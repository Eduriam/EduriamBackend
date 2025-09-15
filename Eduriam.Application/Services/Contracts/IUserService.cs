using Eduriam.Application.DTO.Users;
using Eduriam.Data.Filters;

namespace Eduriam.Application.Services.Contracts
{
    public interface IUserService
    {
        Task FollowUser(string userId);
        Task UnfollowUser(string userId);
        Task<GetUserDTO> GetUser();
        Task<IEnumerable<GetFollowerDTO>> GetFollowing(string userId);
        Task<IEnumerable<GetFollowerDTO>> GetFollowers(string userId);
        GetUserSettingsDTO GetSettings();
        GetUserSettingsDTO ChangeSettings(ChangeUserSettingsDTO changeSettingsDTO);
        Task<IEnumerable<GetUserBriefDTO>> GetUsers(UserFilter filter);
        Task<GetUserPublicDTO> GetUserPublicData(string userId);
        void AccountSetup(AccountSetupDTO accountSetupDTO);
    }
}