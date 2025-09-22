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

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly UserManager<User> _userManager;
    private readonly AppDbContenxt _dbContext;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, UserManager<User> userManager, AppDbContenxt dbContext, IMapper mapper)
    {
        _userRepository = userRepository;
        _userManager = userManager;
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task FollowUser(int userId)
    {
        await _userRepository.Follow(userId);
        _dbContext.SaveChanges();
    }

    public async Task UnfollowUser(int userId)
    {
        await _userRepository.Unfollow(userId);
        _dbContext.SaveChanges();
    }

    public async Task<GetUserModel> GetUser()
    {
        var user = await _userRepository.GetCurrentUserWithCourse();
        ResetStreak(user);

        var userModel = _mapper.Map<GetUserModel>(user);
        userModel.Role = (await _userManager.GetRolesAsync(user)).FirstOrDefault();
        return userModel;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowing(int userId)
    {
        var users = await _userRepository.GetFollowing(userId);
        var userModels = _mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await _userRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowers(int userId)
    {
        var users = await _userRepository.GetFollowers(userId);
        var userModels = _mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await _userRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    private void ResetStreak(User user)
    {
        if (user.LastSessionDate != null)
        {
            if (DateTime.Today > user.LastSessionDate.Value.AddDays(1))
                user.Streak = 0;
        }
        _dbContext.SaveChanges();

    }

    public GetUserSettingsModel GetSettings()
    {
        var user = _userRepository.GetCurrentUser();
        return _mapper.Map<GetUserSettingsModel>(user);
    }

    public GetUserSettingsModel ChangeSettings(ChangeUserSettingsModel changeSettingsModel)
    {
        var user = _userRepository.GetCurrentUser();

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
        _dbContext.SaveChanges();
        return _mapper.Map<GetUserSettingsModel>(user);
    }

    public async Task<IEnumerable<GetUserBriefModel>> GetUsers(UserFilter filter)
    {
        var users = await _userRepository.GetUsers(filter);
        var userModels = _mapper.Map<List<GetUserBriefModel>>(users);
        foreach (var user in userModels)
        {
            if (await _userRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    public async Task<GetUserPublicModel> GetUserPublicData(int userId)
    {
        var user = await _userRepository.GetUserPublicData(userId);
        if (user != null)
        {
            var userModel = _mapper.Map<GetUserPublicModel>(user);
            if (await _userRepository.IsFollowed(user.Id))
                userModel.IsFollowed = true;

            userModel.Followers = await _userRepository.GetUserFollowersCount(userId);
            userModel.Following = await _userRepository.GetUserFollowingCount(userId);
            return userModel;
        }
        else throw new InvalidIDException("User does not exist.");
    }

    public void AccountSetup(AccountSetupModel accountSetupModel)
    {
        var user = _userRepository.GetCurrentUser();
        if (accountSetupModel.DailyGoal != null)
        {
            user.DailyGoalMs = accountSetupModel.DailyGoal * 60 * 1000;
        }
        user.AccountInitialized = true;
        _dbContext.SaveChanges();
    }
}
