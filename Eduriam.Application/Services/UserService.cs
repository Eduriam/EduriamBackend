using AutoMapper;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Services.Contracts;
using Eduriam.Data.Entities;
using Eduriam.Data.Exceptions;
using Eduriam.Data.Filters;
using Eduriam.Data.Unit;

namespace Eduriam.Application.Services;

public class UserService : IUserService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public UserService(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task FollowUser(string userId)
    {
        await _unitOfWork.UserRepository.Follow(userId);
        _unitOfWork.SaveChanges();
    }

    public async Task UnfollowUser(string userId)
    {
        await _unitOfWork.UserRepository.Unfollow(userId);
        _unitOfWork.SaveChanges();
    }

    public async Task<GetUserModel> GetUser()
    {
        var user = await _unitOfWork.UserRepository.GetCurrentUserWithCourse();
        ResetStreak(user);

        var userModel = _mapper.Map<GetUserModel>(user);
        userModel.Role = (await _unitOfWork.UserManager.GetRolesAsync(user)).FirstOrDefault();
        return userModel;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowing(string userId)
    {
        var users = await _unitOfWork.UserRepository.GetFollowing(userId);
        var userModels = _mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await _unitOfWork.UserRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowers(string userId)
    {
        var users = await _unitOfWork.UserRepository.GetFollowers(userId);
        var userModels = _mapper.Map<List<GetFollowerModel>>(users);
        foreach (var user in userModels)
        {
            if (await _unitOfWork.UserRepository.IsFollowed(user.Id))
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
        _unitOfWork.SaveChanges();

    }

    public GetUserSettingsModel GetSettings()
    {
        var user = _unitOfWork.UserRepository.GetCurrentUser();
        return _mapper.Map<GetUserSettingsModel>(user);
    }

    public GetUserSettingsModel ChangeSettings(ChangeUserSettingsModel changeSettingsModel)
    {
        var user = _unitOfWork.UserRepository.GetCurrentUser();

        if (changeSettingsModel.Username != null)
        {
            user.UserName = changeSettingsModel.Username;
        }
        if (changeSettingsModel.Name != null)
        {
            user.Name = changeSettingsModel.Name;
        }
        if (changeSettingsModel.DailyGoal != null)
        {
            user.DailyGoalMs = changeSettingsModel.DailyGoal * 1000;
        }
        _unitOfWork.SaveChanges();
        return _mapper.Map<GetUserSettingsModel>(user);
    }

    public async Task<IEnumerable<GetUserBriefModel>> GetUsers(UserFilter filter)
    {
        var users = await _unitOfWork.UserRepository.GetUsers(filter);
        var userModels = _mapper.Map<List<GetUserBriefModel>>(users);
        foreach (var user in userModels)
        {
            if (await _unitOfWork.UserRepository.IsFollowed(user.Id))
                user.IsFollowed = true;
        }
        return userModels;
    }

    public async Task<GetUserPublicModel> GetUserPublicData(string userId)
    {
        var user = await _unitOfWork.UserRepository.GetUserWithStatsAndFollowers(userId);
        if (user != null)
        {
            var userModel = _mapper.Map<GetUserPublicModel>(user);
            if (await _unitOfWork.UserRepository.IsFollowed(userId))
                userModel.IsFollowed = true;
            userModel.Following = user.Following.Count;
            userModel.Followers = user.Followers.Count;
            return userModel;
        }
        else throw new InvalidIDException("User does not exist.");
    }

    public void AccountSetup(AccountSetupModel accountSetupModel)
    {
        var user = _unitOfWork.UserRepository.GetCurrentUser();
        if (accountSetupModel.DailyGoal != null)
        {
            user.DailyGoalMs = accountSetupModel.DailyGoal * 1000;
        }
        _unitOfWork.SaveChanges();
    }
}
