using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface IUserRepository
{
    User GetCurrentUser();
    Task<User?> GetUserWithStatsAsync(int userId);
    Task FollowAsync(int userId);
    Task UnfollowAsync(int userId);
    Task<IEnumerable<User>> GetFollowingAsync(int userId);
    Task<bool> IsFollowedAsync(int userId);
    Task<IEnumerable<User>> GetFollowersAsync(int userId);
    Task<IEnumerable<User>> GetUsersAsync(UserFilter filter);
    Task<User?> GetCurrentUserWithCourseAsync();
    Task<User?> GetUserWithCourseAsync(int userId);
    Task<User?> GetUserByRefreshTokenHashAsync(string refreshToken);
    Task<User?> GetCurrentUserWithSubscriptionAsync();
    Task<User> GetUserByStripeSubscriptionIdAsync(string subscriptionId);
    Task<User?> GetUserPublicDataAsync(int userId);
    Task<int> GetUserFollowersCountAsync(int userId);
    Task<int> GetUserFollowingCountAsync(int userId);
}
