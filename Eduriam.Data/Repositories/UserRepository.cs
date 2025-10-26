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
    public User GetCurrentUser() => roleGuard.User;

    public async Task<User?> GetCurrentUserWithCourseAsync()
        => await dataContext.Set<User>()
            .Include(u => u.SelectedCourse)
            .FirstOrDefaultAsync(e => e.Id == roleGuard.User.Id);

    public async Task<User?> GetCurrentUserWithSubscriptionAsync()
        => await dataContext.Set<User>()
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(e => e.Id == roleGuard.User.Id);

    public async Task<User> GetUserByStripeSubscriptionIdAsync(string subscriptionId)
        => await dataContext.Set<User>()
            .Include(u => u.Subscription)
            .FirstOrDefaultAsync(u => u.Subscription != null && u.Subscription.StripeSubscriptionId == subscriptionId)
                ?? throw new SubscriptionErrorException("Unknown subscription ID.");

    public async Task<User?> GetUserWithCourseAsync(int userId)
        => await dataContext.Set<User>()
            .Include(u => u.SelectedCourse)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

    public async Task FollowAsync(int userId)
    {
        if (userId == roleGuard.User.Id)
            throw new InvalidIdException("You cannot follow yourself.");

        var userToFollow = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

        userToFollow.Followers.Add(roleGuard.User);
    }

    public async Task UnfollowAsync(int userId)
    {
        var userToUnfollow = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

        userToUnfollow.Followers.Remove(roleGuard.User);
    }

    public async Task<IEnumerable<User>> GetFollowingAsync(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

        return user.Following;
    }

    public async Task<bool> IsFollowedAsync(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
            ?? throw new InvalidIdException("User does not exist.");

        return user.Followers.Contains(roleGuard.User);
    }

    public async Task<IEnumerable<User>> GetFollowersAsync(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

        return user.Followers;
    }

    public async Task<IEnumerable<User>> GetUsersAsync(UserFilter filter)
        => await dataContext.Set<User>()
            .Where(u => filter.SearchName == null
                || (u.Identifier != null && u.Identifier.Contains(filter.SearchName))
                || (u.UserName != null && u.UserName.StartsWith(filter.SearchName)))
            .ToListAsync();

    public async Task<User?> GetUserWithStatsAsync(int userId)
    {
        var weekAgo = DateTime.Today.AddDays(-7);
        return await dataContext.Set<User>()
            .Include(u => u.LearningStats.Where(ls => ls.Date > weekAgo))
            .FirstOrDefaultAsync(e => e.Id == userId);
    }

    public async Task<User?> GetUserByRefreshTokenHashAsync(string refreshToken)
        => await dataContext.Set<User>()
            .FirstOrDefaultAsync(e => e.RefreshToken == refreshToken);

    public async Task<User?> GetUserPublicDataAsync(int userId)
        => await dataContext.Set<User>()
            .FirstOrDefaultAsync(e => e.Id == userId);

    public async Task<int> GetUserFollowersCountAsync(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId);
            
        return user?.Followers.Count ?? 0;
    }

    public async Task<int> GetUserFollowingCountAsync(int userId)
    {
        var user = await dataContext.Set<User>()
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId);
            
        return user?.Following.Count ?? 0;
    }
}
