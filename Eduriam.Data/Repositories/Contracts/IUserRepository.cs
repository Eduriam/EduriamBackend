using Eduriam.Data.Entities;
using Eduriam.Data.Filters;

namespace Eduriam.Data.Repositories.Contracts;

public interface IUserRepository
{
    User GetCurrentUser();
    Task<User?> GetUserWithStatsAndFollowers(int userId);
    Task<User?> GetUserWithStats(int userId);
    Task Follow(int userId);
    Task Unfollow(int userId);
    Task<IEnumerable<User>> GetFollowing(int userId);
    Task<bool> IsFollowed(int userId);
    Task<IEnumerable<User>> GetFollowers(int userId);
    Task<IEnumerable<User>> GetUsers(UserFilter filter);
    Task<User> GetCurrentUserWithCourse();
    Task<User> GetUserWithCourse(int userId);
    Task<User?> GetUserByRefreshTokenHash(string refreshToken);
    Task<User> GetCurrentUserWithSubscription();
    Task<User> GetUserByStripeSubscriptionId(string subscriptionId);
    Task<User?> GetUserPublicData(int userId);
    Task<int> CountFollowers(int userId);
    Task<int> CountFollowing(int userId);
}
