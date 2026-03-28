using Eduriam.Application.Exceptions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Users;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserService(AppDbContext dbContext, ICurrentUserContext userContext, UserManager<User> userManager,
    UserMapper userMapper, IValidator<ChangeUserSettingsModel> settingsValidator,
    IValidator<ChangeUserCourseModel> changeUserCourseValidator) : IUserService
{
    public async Task FollowUserAsync(int userId)
    {
        if (userId == userContext.UserId)
            throw new HandledException("You cannot follow yourself.");

        var currentUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException("User does not exist.");

        var userToFollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

        if (userToFollow.Followers.Any(f => f.Id == currentUser.Id))
            return;

        userToFollow.Followers.Add(currentUser);
        await dbContext.SaveChangesAsync();
    }

    public async Task EnrollInCourseAsync(int courseId)
    {
        var userId = userContext.UserId;

        if (!await dbContext.Courses.AnyAsync(c => c.Id == courseId))
            throw new NotFoundException("Course does not exist.");

        if (await dbContext.UserCourses.AnyAsync(uc => uc.UserId == userId && uc.CourseId == courseId))
            return;

        dbContext.UserCourses.Add(new UserCourse
        {
            UserId = userId,
            CourseId = courseId,
            StudyMode = CourseStudyMode.Learn
        });
        await dbContext.SaveChangesAsync();
    }

    public async Task UnenrollFromCourseAsync(int courseId)
    {
        var userId = userContext.UserId;

        var userCourse = await dbContext.UserCourses
            .FirstOrDefaultAsync(uc => uc.UserId == userId && uc.CourseId == courseId);

        if (userCourse is null)
            return;

        dbContext.UserCourses.Remove(userCourse);
        await dbContext.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<GetUserCourseModel>> GetUserCoursesAsync()
    {
        var userId = userContext.UserId;

        var rows = await dbContext.UserCourses
            .AsNoTracking()
            .Where(uc => uc.UserId == userId)
            .Include(uc => uc.Course)
            .ToListAsync();

        return userMapper.ToGetUserCourseModels(rows).ToList();
    }

    public async Task UnfollowUserAsync(int userId)
    {
        var currentUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException("User does not exist.");

        var userToUnfollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

        if (!userToUnfollow.Followers.Any(f => f.Id == currentUser.Id))
            return;

        userToUnfollow.Followers.Remove(currentUser);

        await dbContext.SaveChangesAsync();
    }

    public async Task<GetUserModel> GetUserAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Avatar)
            .Include(u => u.Subscriptions)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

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

        var userModels = userMapper.ToGetFollowerModels(user.Following)
            .ToList();

        var followedBackByIds = await dbContext.Following.Where(f => f.FolloweeId == userContext.UserId)
            .Select(f => f.FolloweeId)
            .ToHashSetAsync();

        foreach (var u in userModels.Where(u => followedBackByIds.Contains(u.Id)))
        {
            u.IsFollowed = true;
        }

        return userModels;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowersAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException("User does not exist.");

        var userModels = userMapper.ToGetFollowerModels(user.Followers).ToList();

        var followingIds = await dbContext.Following.Where(f => f.FollowerId == userContext.UserId)
            .Select(f => f.FolloweeId)
            .ToHashSetAsync();

        foreach (var u in userModels.Where(u => followingIds.Contains(u.Id)))
        {
            u.IsFollowed = true;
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

    public async Task<GetUserSettingsModel> GetSettingsAsync()
    {
        var user = await dbContext.Users
            .Include(u => u.Avatar)
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new HandledException("User does not exist.");

        return userMapper.ToGetUserSettingsModel(user);
    }

    public async Task<GetUserSettingsModel> ChangeSettingsAsync(JsonPatchDocument<ChangeUserSettingsModel> patchDoc)
    {
        var user = await dbContext.Users
            .Include(u => u.Avatar)
            .Include(u => u.Preferences)
            .ThenInclude(u => u.Courses)
            .Include(u => u.Preferences)
            .ThenInclude(u => u.Notifications)
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException("");

        var model = userMapper.ToChangeUserSettingsModel(user);


        patchDoc.ApplyTo(model, error => {
            throw new HandledException("Validation failed.");
        });

        var validationResult = await settingsValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new HandledException($"Validation failed: {errors}");
        }

        user.Name = model.Name!;
        user.UserName = model.Username;
        user.DailyGoal = model.DailyGoal!.Value;
        user.Preferences ??= new Preferences();

        user.Preferences.ThemeMode = model.Theme ?? ThemeMode.System;

        UpdateCoursePreferences();
        UpdateNotifications();
        UpdateAvatar();

        await dbContext.SaveChangesAsync();
        return userMapper.ToGetUserSettingsModel(user);

        void UpdateCoursePreferences()
        {
            model.CoursePreferences ??= new CoursePreferencesModel();

            user.Preferences.Courses ??= new CoursePreferences();
            user.Preferences.Courses.AreaOfInterest = model.CoursePreferences.AreaOfInterest;
            user.Preferences.Courses.CodingExperience = model.CoursePreferences.CodingExperience;
            user.Preferences.Courses.UserGoal = model.CoursePreferences.UserGoal;
        }

        void UpdateNotifications()
        {
            model.NotificationPreferences ??= new NotificationPreferencesModel();

            user.Preferences.Notifications ??= new NotificationPreferences();
            user.Preferences.Notifications.DailyPractice = model.NotificationPreferences.DailyPractice;
            user.Preferences.Notifications.FriendActivity = model.NotificationPreferences.FriendActivity;
            user.Preferences.Notifications.LeaderboardStatus = model.NotificationPreferences.LeaderboardStatus;
            user.Preferences.Notifications.NewFollower = model.NotificationPreferences.NewFollower;
            user.Preferences.Notifications.StreakFreezeUsed = model.NotificationPreferences.StreakFreezeUsed;
        }   

        void UpdateAvatar()
        {
            model.Avatar ??= new UpdateAvatarModel();

            user.Avatar ??= new Avatar();
            user.Avatar.UserId = user.Id;
            user.Avatar.Accessories = model.Avatar!.Accessories;
            user.Avatar.BackgroundColor = model.Avatar.BackgroundColor;
            user.Avatar.Beard = model.Avatar.Beard;
            user.Avatar.BeardColor = model.Avatar.BeardColor;
            user.Avatar.EyeColor = model.Avatar.EyeColor;
            user.Avatar.Eyes = model.Avatar.Eyes;
            user.Avatar.Expression = model.Avatar.Expression;
            user.Avatar.GlassesColor = model.Avatar.GlassesColor;
            user.Avatar.Hair = model.Avatar.Hair;
            user.Avatar.HairColor = model.Avatar.HairColor;
            user.Avatar.Headwear = model.Avatar.Headwear;
            user.Avatar.SkinColor = model.Avatar.SkinColor;
        }
    }

    public async Task ChangeUserCourseAsync(int courseId, JsonPatchDocument<ChangeUserCourseModel> patchDoc)
    {
        var userId = userContext.UserId;

        var userCourse = await dbContext.UserCourses
            .FirstOrDefaultAsync(uc => uc.UserId == userId && uc.CourseId == courseId)
                ?? throw new NotFoundException("You are not enrolled in this course.");

        var model = userMapper.ToChangeUserCourseModel(userCourse);

        patchDoc.ApplyTo(model, _ => throw new HandledException("Validation failed."));

        var validationResult = await changeUserCourseValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            throw new HandledException("Validation failed.");
        }

        userCourse.StudyMode = model.StudyMode!.Value;
        await dbContext.SaveChangesAsync();
    }

    public async Task<PagedResult<GetUserBriefModel>> GetUsersAsync(UserFilter filter)
    {
        var query = dbContext.Users
            .Where(u => filter.SearchName == null
                || (u.Name != null && u.Name.Contains(filter.SearchName))
                || (u.UserName != null && u.UserName.StartsWith(filter.SearchName)));

        var pagedUsers = await query.ToPagedResultAsync(filter);

        var userModels = userMapper.ToGetUserBriefModels(pagedUsers.Items)
            .ToList();

        foreach (var user in userModels)
            if (await dbContext.Following.AnyAsync(f => f.FollowerId == userContext.UserId && f.FolloweeId == user.Id))
                user.IsFollowed = true;

        return new PagedResult<GetUserBriefModel>(
            userModels,
            pagedUsers.TotalItems,
            pagedUsers.Page,
            pagedUsers.PageSize);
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
