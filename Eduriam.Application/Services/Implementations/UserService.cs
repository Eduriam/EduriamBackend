using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Users;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Application.Exceptions;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserService(AppDbContext dbContext, ICurrentUserContext userContext, UserManager<User> userManager,
    UserMapper userMapper) : IUserService
{
    public async Task FollowUserAsync(int userId)
    {
        if (userId == userContext.UserId)
            throw new HandledException("You cannot follow yourself.");

        var currentUser = await dbContext.Users
            .FirstAsync(u => u.Id == userContext.UserId);

        var userToFollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

        userToFollow.Followers.Add(currentUser);
        await dbContext.SaveChangesAsync();
    }

    public async Task UnfollowUserAsync(int userId)
    {
        var currentUser = await dbContext.Users
            .FirstAsync(u => u.Id == userContext.UserId);

        var userToUnfollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

        userToUnfollow.Followers.Remove(currentUser);
        await dbContext.SaveChangesAsync();
    }

    public async Task<GetUserModel> GetUserAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == userId);

        if (user == null)
        {
            throw new NotFoundException("User does not exist.");
        }

        await ResetStreakAsync(user);

        var userModel = userMapper.ToGetUserModel(user);
        userModel.Role = (await userManager.GetRolesAsync(user))[0];
        
        var now = DateTime.UtcNow;
        var activeSub = user.Subscriptions
            .Where(s => s.PeriodStart <= now && s.PeriodEnd >= now)
            .OrderByDescending(s => s.PeriodEnd)
            .FirstOrDefault(); 
            
        if (activeSub != null) {
            userModel.ActiveSubscription = new SubscriptionModel {
                PeriodStart = activeSub.PeriodStart,
                PeriodEnd = activeSub.PeriodEnd,
                Status = activeSub.Status
            };
        }
        
        return userModel;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowingAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

        var userModels = userMapper.ToGetFollowerModels(user.Following).ToList();
        foreach (var u in userModels)
            if (await dbContext.Following.AnyAsync(f => f.FollowerId == userContext.UserId && f.FolloweeId == u.Id))
                u.IsFollowed = true;

        return userModels;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowersAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

        var userModels = userMapper.ToGetFollowerModels(user.Followers).ToList();
        foreach (var u in userModels)
            if (await dbContext.Following.AnyAsync(f => f.FollowerId == userContext.UserId && f.FolloweeId == u.Id))
                u.IsFollowed = true;
        return userModels;
    }

    private async Task ResetStreakAsync(User user)
    {
        if (user.LastSessionDate != null && DateTime.Today > user.LastSessionDate.Value.AddDays(1))
        {
            user.Streak = 0;
            await dbContext.SaveChangesAsync();
        }
    }

    public GetUserSettingsModel GetSettings()
    {
        var user = dbContext.Users.First(u => u.Id == userContext.UserId);
        return userMapper.ToGetUserSettingsModel(user);
    }

    public async Task<GetUserSettingsModel> ChangeSettingsAsync(ChangeUserSettingsModel model)
    {
        var user = await dbContext.Users.FirstAsync(u => u.Id == userContext.UserId);

        if (model.Name != null)
            user.Name = model.Name;
        if (model.Username != null)
            user.UserName = model.Username;

        await dbContext.SaveChangesAsync();
        return userMapper.ToGetUserSettingsModel(user);
    }

    public async Task<PagedResult<GetUserBriefModel>> GetUsersAsync(UserFilter filter)
    {
        var query = dbContext.Users
            .Where(u => filter.SearchName == null
                || (u.Name != null && u.Name.Contains(filter.SearchName))
                || (u.UserName != null && u.UserName.StartsWith(filter.SearchName)));

        var pagedUsers = await query.ToPagedResultAsync(filter);

        var userModels = userMapper.ToGetUserBriefModels(pagedUsers.Items).ToList();
        foreach (var user in userModels)
            if (await dbContext.Following.AnyAsync(f => f.FollowerId == userContext.UserId && f.FolloweeId == user.Id))
                user.IsFollowed = true;
        return new PagedResult<GetUserBriefModel>(
            userModels,
            pagedUsers.TotalItems,
            pagedUsers.Page,
            pagedUsers.PageSize);
    }

    public async Task<GetUserPublicModel> GetUserPublicDataAsync(int userId)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(e => e.Id == userId)
            ?? throw new NotFoundException("User does not exist.");

        var userModel = userMapper.ToGetUserPublicModel(user);
        if (await dbContext.Following.AnyAsync(f => f.FollowerId == userContext.UserId && f.FolloweeId == user.Id))
            userModel.IsFollowed = true;

        var userWithFollowers = await dbContext.Users
            .Include(u => u.Followers)
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId);

        userModel.Followers = userWithFollowers?.Followers.Count ?? 0;
        userModel.Following = userWithFollowers?.Following.Count ?? 0;
        return userModel;
    }

    public async Task SetUpAccountAsync(int userId, AccountSetupModel model)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userContext.UserId);

        if (user == null)
        {
            throw new NotFoundException("User does not exist.");
        }

        user.AccountInitialized = true;
        user.DailyGoal = model.DailyGoal!.Value;
        await dbContext.SaveChangesAsync();
    }

}
