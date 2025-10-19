using AutoMapper;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Repositories.Contracts;
using Microsoft.AspNetCore.Identity;

namespace Eduriam.Application.Services;

public class UserService(IUserRepository userRepository, UserManager<User> userManager, AppDbContenxt dbContext, IMapper mapper) : IUserService
{
    public async Task FollowUserAsync(int userId)
    {
        await userRepository.FollowAsync(userId);
        await dbContext.SaveChangesAsync();
    }

    public async Task UnfollowUserAsync(int userId)
    {
        await userRepository.UnfollowAsync(userId);
        await dbContext.SaveChangesAsync();
    }

    public async Task<GetUserModel> GetUserAsync()
    {
        var user = await userRepository.GetCurrentUserWithCourseAsync();
        await ResetStreakAsync(user);

        var userModel = mapper.Map<GetUserModel>(user);
        userModel.Role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        
        return userModel;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowingAsync(int userId)
    {
        var users = await userRepository.GetFollowingAsync(userId);
        var userModels = mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await userRepository.IsFollowedAsync(user.Id))
                user.IsFollowed = true;
        }

        return userModels;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowersAsync(int userId)
    {
        var users = await userRepository.GetFollowersAsync(userId);
        var userModels = mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await userRepository.IsFollowedAsync(user.Id))
                user.IsFollowed = true;
        }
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
        var user = userRepository.GetCurrentUser();
        return mapper.Map<GetUserSettingsModel>(user);
    }

    public async Task<GetUserSettingsModel> ChangeSettingsAsync(ChangeUserSettingsModel changeSettingsModel)
    {
        var user = userRepository.GetCurrentUser();

        if (changeSettingsModel.Name != null)
        {
            user.Identifier = changeSettingsModel.Name;
        }
        if (changeSettingsModel.Username != null)
        {
            user.UserName = changeSettingsModel.Username;
        }
        if (changeSettingsModel.DailyGoal != null)
        {
            user.DailyGoalMs = changeSettingsModel.DailyGoal * 60 * 1000;
        }

        await dbContext.SaveChangesAsync();
        return mapper.Map<GetUserSettingsModel>(user);
    }

    public async Task<IEnumerable<GetUserBriefModel>> GetUsersAsync(UserFilter filter)
    {
        var users = await userRepository.GetUsersAsync(filter);
        var userModels = mapper.Map<List<GetUserBriefModel>>(users);
        foreach (var user in userModels)
        {
            if (await userRepository.IsFollowedAsync(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    public async Task<GetUserPublicModel> GetUserPublicDataAsync(int userId)
    {
        var user = await userRepository.GetUserPublicDataAsync(userId) ?? throw new InvalidIdException("User does not exist.");

        var userModel = mapper.Map<GetUserPublicModel>(user);
        if (await userRepository.IsFollowedAsync(user.Id))
            userModel.IsFollowed = true;

        userModel.Followers = await userRepository.GetUserFollowersCountAsync(userId);
        userModel.Following = await userRepository.GetUserFollowingCountAsync(userId);
        return userModel;
    }

    public async Task AccountSetupAsync(AccountSetupModel accountSetupModel)
    {
        var user = userRepository.GetCurrentUser();
        if (accountSetupModel.DailyGoal != null)
        {
            user.DailyGoalMs = accountSetupModel.DailyGoal * 60 * 1000;
        }
        user.AccountInitialized = true;
        await dbContext.SaveChangesAsync();
    }
}
