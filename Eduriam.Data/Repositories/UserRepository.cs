using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class UserRepository(AppDbContenxt dataContext, IRoleGuard roleGuard) : IUserRepository
{
    public User GetCurrentUser() => roleGuard.user;

    public async Task<User?> GetCurrentUserWithCourse()
        => await dataContext.Set<User>()
            .Include(u => u.SelectedCourse)
            .FirstOrDefaultAsync(e => e.Id == roleGuard.user.Id);

    public async Task<User?> GetCurrentUserWithSubscription()
        => await dataContext.Set<User>()
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(e => e.Id == roleGuard.user.Id);

    public async Task<User> GetUserByStripeSubscriptionId(string subscriptionId)
        => await dataContext.Set<User>()
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(u => u.Subscription != null && u.Subscription.StripeSubscriptionId == subscriptionId)
                ?? throw new SubscriptionErrorException("Unknown subscription ID.");

    public async Task<User?> GetUserWithCourse(int userId)
        => await dataContext.Set<User>()
            .Include(u => u.SelectedCourse)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIDException("User does not exist.");

    public async Task Follow(int userId)
    {
        if (userId == roleGuard.user.Id)
            throw new InvalidIDException("You cannot follow yourself.");

        var userToFollow = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIDException("User does not exist.");

        userToFollow.Followers.Add(roleGuard.user);
    }

    public async Task Unfollow(int userId)
    {
        var userToUnfollow = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIDException("User does not exist.");

        userToUnfollow.Followers.Remove(roleGuard.user);
    }

    public async Task<IEnumerable<User>> GetFollowing(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIDException("User does not exist.");

        return user.Following;
    }

    public async Task<bool> IsFollowed(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
            ?? throw new InvalidIDException("User does not exist.");

        return user.Followers.Contains(roleGuard.user);
    }

    public async Task<IEnumerable<User>> GetFollowers(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIDException("User does not exist.");

        return user.Followers;
    }

    public async Task<IEnumerable<User>> GetUsers(UserFilter filter)
        => await dataContext.Set<User>()
            .Where(u => filter.SearchName == null
                || (u.Name != null && u.Name.Contains(filter.SearchName))
                || (u.UserName != null && u.UserName.StartsWith(filter.SearchName)))
            .ToListAsync();

    public async Task<User?> GetUserWithStats(int userId)
    {
        var weekAgo = DateTime.Today.AddDays(-7);
        return await dataContext.Set<User>()
            .Include(u => u.LearningStats.Where(ls => ls.Date > weekAgo))
            .FirstOrDefaultAsync(e => e.Id == userId);
    }

    public async Task<User?> GetUserByRefreshTokenHash(string refreshToken)
        => await dataContext.Set<User>()
            .FirstOrDefaultAsync(e => e.RefreshToken == refreshToken);

    public async Task<User?> GetUserPublicData(int userId)
        => await dataContext.Set<User>()
            .FirstOrDefaultAsync(e => e.Id == userId);

    public async Task<int> GetUserFollowersCount(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId);
            
        return user?.Followers.Count ?? 0;
    }

    public async Task<int> GetUserFollowingCount(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId);
            
        return user?.Following.Count ?? 0;
    }
}
