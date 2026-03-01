using AutoMapper;
using Eduriam.Application.Models.Users;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserService(AppDbContext dbContext, ICurrentUserContext userContext, UserManager<User> userManager, IMapper mapper) : IUserService
{
    public async Task FollowUserAsync(int userId)
    {
        if (userId == userContext.UserId)
            throw new InvalidIdException("You cannot follow yourself.");

        var currentUser = await dbContext.Users
            .FirstAsync(u => u.Id == userContext.UserId);

        var userToFollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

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
                ?? throw new InvalidIdException("User does not exist.");

        userToUnfollow.Followers.Remove(currentUser);
        await dbContext.SaveChangesAsync();
    }

    public async Task<GetUserModel> GetUserAsync()
    {
        var user = await dbContext.Users
            .FirstOrDefaultAsync(e => e.Id == userContext.UserId);

        await ResetStreakAsync(user);

        var userModel = mapper.Map<GetUserModel>(user);
        userModel.Role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        
        return userModel;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowingAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

        var userModels = mapper.Map<List<GetFollowerModel>>(user.Following);
        foreach (var u in userModels)
            if (await IsFollowedAsync(u.Id))
                u.IsFollowed = true;

        return userModels;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowersAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new InvalidIdException("User does not exist.");

        var userModels = mapper.Map<List<GetFollowerModel>>(user.Followers);
        foreach (var u in userModels)
            if (await IsFollowedAsync(u.Id))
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
        return mapper.Map<GetUserSettingsModel>(user);
    }

    public async Task<GetUserSettingsModel> ChangeSettingsAsync(ChangeUserSettingsModel changeSettingsModel)
    {
        var user = await dbContext.Users.FirstAsync(u => u.Id == userContext.UserId);

        if (changeSettingsModel.Name != null)
            user.Identifier = changeSettingsModel.Name;
        if (changeSettingsModel.Username != null)
            user.UserName = changeSettingsModel.Username;
        if (changeSettingsModel.DailyGoal != null)
            user.DailyGoalMs = changeSettingsModel.DailyGoal * 60 * 1000;

        await dbContext.SaveChangesAsync();
        return mapper.Map<GetUserSettingsModel>(user);
    }

    public async Task<PagedResult<GetUserBriefModel>> GetUsersAsync(UserFilter filter)
    {
        var query = dbContext.Users
            .Where(u => filter.SearchName == null
                || (u.Identifier != null && u.Identifier.Contains(filter.SearchName))
                || (u.UserName != null && u.UserName.StartsWith(filter.SearchName)));

        var pagedUsers = await query.ToPagedResultAsync(filter);

        var userModels = mapper.Map<List<GetUserBriefModel>>(pagedUsers.Items);
        foreach (var user in userModels)
            if (await IsFollowedAsync(user.Id))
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
            ?? throw new InvalidIdException("User does not exist.");

        var userModel = mapper.Map<GetUserPublicModel>(user);
        if (await IsFollowedAsync(user.Id))
            userModel.IsFollowed = true;

        var userWithFollowers = await dbContext.Users
            .Include(u => u.Followers)
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId);

        userModel.Followers = userWithFollowers?.Followers.Count ?? 0;
        userModel.Following = userWithFollowers?.Following.Count ?? 0;
        return userModel;
    }

    public async Task AccountSetupAsync(AccountSetupModel accountSetupModel)
    {
        var user = await dbContext.Users.FirstAsync(u => u.Id == userContext.UserId);
        if (accountSetupModel.DailyGoal != null)
            user.DailyGoalMs = accountSetupModel.DailyGoal * 60 * 1000;
        await dbContext.SaveChangesAsync();
    }

    private async Task<bool> IsFollowedAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
            ?? throw new InvalidIdException("User does not exist.");

        return user.Followers.Any(f => f.Id == userContext.UserId);
    }
}
