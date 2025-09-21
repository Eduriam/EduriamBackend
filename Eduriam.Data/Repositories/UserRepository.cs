using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContenxt _dataContext;
    private readonly IRoleGuard _roleGuard;
    public UserRepository(AppDbContenxt dataContext, IRoleGuard roleGuard)
    {
        _dataContext = dataContext;
        _roleGuard = roleGuard;
    }
    public User GetCurrentUser()
    {
        return _roleGuard.user;
    }

    public async Task<User> GetCurrentUserWithCourse()
    {
        var userId = _roleGuard.user.Id;
        return await _dataContext.Set<User>().Include(u => u.SelectedCourse).FirstOrDefaultAsync(e => e.Id == userId);
    }

    public async Task<User> GetCurrentUserWithSubscription()
    {
        var userId = _roleGuard.user.Id;
        return await _dataContext.Set<User>().Include(u => u.Subscription).FirstOrDefaultAsync(e => e.Id == userId);
    }

    public async Task<User> GetUserByStripeSubscriptionId(string subscriptionId)
    {
        var user = await _dataContext.Set<User>().Include(u => u.Subscription).Where(u => u.Subscription != null && u.Subscription.StripeSubscriptionId == subscriptionId)
            .FirstOrDefaultAsync();
        if (user != null)
        {
            return user;
        }
        else throw new SubscriptionErrorException("Unknown subscription ID.");
    }

    public async Task<User> GetUserWithCourse(int userId)
    {
        var user = await _dataContext.Set<User>().Include(u => u.SelectedCourse).FirstOrDefaultAsync(e => e.Id == userId);
        if (user != null)
        {
            return user;
        }
        else throw new InvalidIDException("User does not exist.");
    }


    public async Task Follow(int userId)
    {
        if (userId != _roleGuard.user.Id)
        {
            var userToFollow = await _dataContext.Set<User>().Include(u => u.Followers).FirstOrDefaultAsync(e => e.Id == userId);
            if (userToFollow != null)
            {
                userToFollow.Followers.Add(_roleGuard.user);
            }
            else throw new InvalidIDException("User does not exist.");
        }
        else throw new InvalidIDException("You cannot follow yourself.");

    }

    public async Task Unfollow(int userId)
    {
        var userToUnfollow = await _dataContext.Set<User>().Include(u => u.Followers).FirstOrDefaultAsync(e => e.Id == userId);
        if (userToUnfollow != null)
        {
            userToUnfollow.Followers.Remove(_roleGuard.user);
        }
        else throw new InvalidIDException("User does not exist.");
    }

    public async Task<IEnumerable<User>> GetFollowing(int userId)
    {
        var user = await _dataContext.Set<User>().Include(u => u.Following).FirstOrDefaultAsync(e => e.Id == userId);
        if (user != null)
        {
            return user.Following;
        }
        else throw new InvalidIDException("User does not exist.");
    }

    public async Task<bool> IsFollowed(int userId)
    {
        var user = await _dataContext.Set<User>().Include(u => u.Followers).FirstOrDefaultAsync(e => e.Id == userId);
        if (user != null)
        {
            return user.Followers.Contains(_roleGuard.user);
        }
        else throw new InvalidIDException("User does not exist.");
    }

    public async Task<IEnumerable<User>> GetFollowers(int userId)
    {
        var user = await _dataContext.Set<User>().Include(u => u.Followers).FirstOrDefaultAsync(e => e.Id == userId);
        if (user != null)
        {
            return user.Followers;
        }
        else throw new InvalidIDException("User does not exist.");
    }

    public async Task<IEnumerable<User>> GetUsers(UserFilter filter)
    {
        return await _dataContext.Set<User>().Where(u => filter.SearchName == null || u.Name != null && u.Name.Contains(filter.SearchName) || u.UserName != null && u.UserName.StartsWith(filter.SearchName)).ToListAsync();
    }

    public async Task<User?> GetUserWithStatsAndFollowers(int userId)
    {
        var weekAgo = DateTime.Today.AddDays(-7);
        return await _dataContext.Set<User>().Include(u => u.Followers).Include(u => u.Following).Include(u => u.LearningStats.Where(ls => ls.Date > weekAgo)).FirstOrDefaultAsync(e => e.Id == userId);
    }

    public async Task<User?> GetUserWithStats(int userId)
    {
        var weekAgo = DateTime.Today.AddDays(-7);
        return await _dataContext.Set<User>().Include(u => u.LearningStats.Where(ls => ls.Date > weekAgo)).FirstOrDefaultAsync(e => e.Id == userId);
    }

    public async Task<User?> GetUserByRefreshTokenHash(string refreshToken)
    {
        return await _dataContext.Set<User>().FirstOrDefaultAsync(e => e.RefreshToken == refreshToken);
    }

    public async Task<User?> GetUserPublicData(int userId)
    {
        return await _dataContext.Set<User>().FirstOrDefaultAsync(e => e.Id == userId);
    }

    public async Task<int> CountFollowers(int userId)
    {
        var user = await _dataContext.Set<User>().Include(u => u.Followers).FirstOrDefaultAsync(e => e.Id == userId);
        return user?.Followers.Count ?? 0;
    }

    public async Task<int> CountFollowing(int userId)
    {
        var user = await _dataContext.Set<User>().Include(u => u.Following).FirstOrDefaultAsync(e => e.Id == userId);
        return user?.Following.Count ?? 0;
    }
}
