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
    public async Task FollowUser(int userId)
    {
        await userRepository.Follow(userId);
        await dbContext.SaveChangesAsync();
    }

    public async Task UnfollowUser(int userId)
    {
        await userRepository.Unfollow(userId);
        await dbContext.SaveChangesAsync();
    }

    public async Task<GetUserModel> GetUser()
    {
        var user = await userRepository.GetCurrentUserWithCourse();
        await ResetStreak(user);

        var userModel = mapper.Map<GetUserModel>(user);
        userModel.Role = (await userManager.GetRolesAsync(user)).FirstOrDefault();
        
        return userModel;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowing(int userId)
    {
        var users = await userRepository.GetFollowing(userId);
        var userModels = mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await userRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }

        return userModels;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowers(int userId)
    {
        var users = await userRepository.GetFollowers(userId);
        var userModels = mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await userRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    private async Task ResetStreak(User user)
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

    public async Task<GetUserSettingsModel> ChangeSettings(ChangeUserSettingsModel changeSettingsModel)
    {
        var user = userRepository.GetCurrentUser();

        if (changeSettingsModel.Name != null)
        {
            user.Name = changeSettingsModel.Name;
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

    public async Task<IEnumerable<GetUserBriefModel>> GetUsers(UserFilter filter)
    {
        var users = await userRepository.GetUsers(filter);
        var userModels = mapper.Map<List<GetUserBriefModel>>(users);
        foreach (var user in userModels)
        {
            if (await userRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    public async Task<GetUserPublicModel> GetUserPublicData(int userId)
    {
        var user = await userRepository.GetUserPublicData(userId) ?? throw new InvalidIdException("User does not exist.");

        var userModel = mapper.Map<GetUserPublicModel>(user);
        if (await userRepository.IsFollowed(user.Id))
            userModel.IsFollowed = true;

        userModel.Followers = await userRepository.GetUserFollowersCount(userId);
        userModel.Following = await userRepository.GetUserFollowingCount(userId);
        return userModel;
    }

    public async Task AccountSetup(AccountSetupModel accountSetupModel)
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
