using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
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
    UserMapper userMapper, AchievementMapper achievementMapper, IValidator<ChangeUserSettingsModel> settingsValidator,
    IValidator<ChangeUserCourseModel> changeUserCourseValidator, INoticeService noticeService) : IUserService
{
    public async Task FollowUserAsync(int userId)
    {
        if (userId == userContext.UserId)
            throw new HandledException(ErrorCodes.CannotFollowYourself);

        var currentUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        var userToFollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        if (userToFollow.Followers.Any(f => f.Id == currentUser.Id))
            return;

        userToFollow.Followers.Add(currentUser);
        await dbContext.SaveChangesAsync();
    }

    public async Task EnrollInCourseAsync(int courseId)
    {
        var userId = userContext.UserId;

        if (!await dbContext.Courses.AnyAsync(c => c.Id == courseId))
            throw new NotFoundException(ErrorCodes.CourseNotFound);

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

        var models = userMapper.ToGetUserCourseModels(rows).ToList();
        await PopulateUserCourseModelsAsync(userId, rows, models);
        return models;
    }

    public async Task UnfollowUserAsync(int userId)
    {
        var currentUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        var userToUnfollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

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
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        await ResetStreakAsync(user);

        var userModel = userMapper.ToGetUserModel(user);
        userModel.StreakFreezes = await dbContext.UserShopItems
            .CountAsync(i => i.UserId == user.Id && i.ConsumedAt == null && i.ShopItem.Type == ShopItemType.StreakFreeze);
        userModel.Role = (await userManager.GetRolesAsync(user))[0];
        
        var now = DateTime.UtcNow;
        var activeSub = user.Subscriptions
            .Where(s => s.PeriodStart <= now && s.PeriodEnd >= now)
            .OrderByDescending(s => s.PeriodEnd)
            .FirstOrDefault();

        if (activeSub is not null)
            userModel.ActiveSubscription = userMapper.ToSubscriptionModel(activeSub);
        
        return userModel;
    }

    public async Task<GetUserPublicProfileModel> GetUserPublicProfileAsync(int userId)
    {
        var user = await dbContext.Users
            .AsNoTracking()
            .Include(u => u.Avatar)
            .Include(u => u.UserCourses)
            .ThenInclude(uc => uc.Course)
            .FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        var followersCount = await dbContext.Following.CountAsync(f => f.FolloweeId == userId);
        var followingCount = await dbContext.Following.CountAsync(f => f.FollowerId == userId);

        var model = userMapper.ToGetUserPublicProfileModel(user);
        model.Followers = followersCount;
        model.Following = followingCount;
        model.IsFollowed = await dbContext.Following.AnyAsync(f =>
            f.FollowerId == userContext.UserId && f.FolloweeId == userId);

        var enrollments = user.UserCourses.OrderBy(uc => uc.CourseId).ToList();
        var courseModels = userMapper.ToGetUserCourseModels(enrollments).ToList();
        await PopulateUserCourseModelsAsync(userId, enrollments, courseModels);
        model.Courses = courseModels;

        var userAchievements = await dbContext.UserAchievements
            .AsNoTracking()
            .Where(ua => ua.UserId == userId)
            .Include(ua => ua.Achievement)
            .OrderByDescending(ua => ua.UnlockedAt)
            .ThenByDescending(ua => ua.AchievementId)
            .ToListAsync();
        model.Achievements = userAchievements
            .Select(ua => achievementMapper.ToUserAchievementModel(ua.Achievement, ua.UnlockedAt))
            .ToList();

        return model;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowingAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        var userModels = userMapper.ToGetFollowerModels(user.Following)
            .ToList();

        var followedBackByIds = await dbContext.Following
            .Where(f => f.FolloweeId == userContext.UserId)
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
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        var userModels = userMapper.ToGetFollowerModels(user.Followers).ToList();

        var followingIds = await dbContext.Following
            .Where(f => f.FollowerId == userContext.UserId)
            .Select(f => f.FolloweeId)
            .ToHashSetAsync();

        foreach (var u in userModels.Where(u => followingIds.Contains(u.Id)))
        {
            u.IsFollowed = true;
        }

        return userModels;
    }

    private async Task PopulateUserCourseModelsAsync(
        int userId,
        IReadOnlyList<UserCourse> enrollments,
        List<GetUserCourseModel> models)
    {
        if (models.Count != enrollments.Count)
            throw new ArgumentException("Models and enrollments must align.", nameof(models));

        var courseIds = enrollments.Select(e => e.CourseId).Distinct().ToList();
        var lessonTotals = await GetLessonCountsByCourseAsync(courseIds);
        var completedByCourse = await GetCompletedLessonCountsByUserAndCoursesAsync(userId, courseIds);

        for (var i = 0; i < models.Count; i++)
        {
            var uc = enrollments[i];
            var total = lessonTotals.GetValueOrDefault(uc.CourseId);
            var done = completedByCourse.GetValueOrDefault(uc.CourseId);
            models[i].UserProgress = total == 0
                ? 0
                : (int)Math.Clamp(Math.Round(100.0 * done / total), 0, 100);
        }
    }

    private async Task<Dictionary<int, int>> GetLessonCountsByCourseAsync(List<int> courseIds)
    {
        if (courseIds.Count == 0)
            return new Dictionary<int, int>();

        var rows = await dbContext.Lessons
            .AsNoTracking()
            .Where(l => courseIds.Contains(l.Section.Chapter.CourseId))
            .GroupBy(l => l.Section.Chapter.CourseId)
            .Select(g => new { CourseId = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(e => e.CourseId, e => e.Count);
    }

    private async Task<Dictionary<int, int>> GetCompletedLessonCountsByUserAndCoursesAsync(
        int userId,
        List<int> courseIds)
    {
        if (courseIds.Count == 0)
            return new Dictionary<int, int>();

        var rows = await dbContext.UserLessons
            .AsNoTracking()
            .Where(ul => ul.UserId == userId && ul.IsCompleted && courseIds.Contains(ul.Lesson.Section.Chapter.CourseId))
            .GroupBy(ul => ul.Lesson.Section.Chapter.CourseId)
            .Select(g => new { CourseId = g.Key, Count = g.Count() })
            .ToListAsync();

        return rows.ToDictionary(e => e.CourseId, e => e.Count);
    }

    private async Task ResetStreakAsync(User user)
    {
        var today = DateTime.UtcNow.Date;
        var last = user.LastSessionDate?.Date;
        if (last is null)
            return;

        if (today > last.Value.AddDays(1))
        {
            if (user.Streak > 0)
                await noticeService.TryAddStreakLostNoticeAsync(user.Id, user.Streak);

            user.Streak = 0;
            await dbContext.SaveChangesAsync();
        }
    }

    public async Task<GetUserSettingsModel> GetSettingsAsync()
    {
        var user = await dbContext.Users
            .Include(u => u.Avatar)
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new HandledException(ErrorCodes.UserNotFound);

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
                ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        var model = userMapper.ToChangeUserSettingsModel(user);


        patchDoc.ApplyTo(model, _ => throw new HandledException(ErrorCodes.ValidationFailed));

        var validationResult = await settingsValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage));
            throw new HandledException(ErrorCodes.ValidationFailed);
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
                ?? throw new NotFoundException(ErrorCodes.EnrollmentNotFound);

        var model = userMapper.ToChangeUserCourseModel(userCourse);

        patchDoc.ApplyTo(model, _ => throw new HandledException(ErrorCodes.ValidationFailed));

        var validationResult = await changeUserCourseValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            throw new HandledException(ErrorCodes.ValidationFailed);
        }

        userCourse.StudyMode = model.StudyMode!.Value;
        await dbContext.SaveChangesAsync();
    }

    public async Task<PagedResult<GetUserSimpleModel>> GetUsersAsync(UserFilter filter)
    {
        IQueryable<User> query = dbContext.Users
            .AsNoTracking()
            .Include(u => u.Avatar);

        if (!string.IsNullOrWhiteSpace(filter.SearchName))
        {
            var term = filter.SearchName;
            query = query.Where(u =>
                (u.Name != null && u.Name.Contains(term))
                || (u.UserName != null && u.UserName.Contains(term)));
        }

        var pagedUsers = await query.ToPagedResultAsync(filter);

        var userModels = userMapper.ToGetUserSimpleModels(pagedUsers.Items).ToList();

        if (userModels.Count > 0)
        {
            var pageIds = pagedUsers.Items.Select(u => u.Id).ToList();
            var followedIds = await dbContext.Following
                .Where(f => f.FollowerId == userContext.UserId && pageIds.Contains(f.FolloweeId))
                .Select(f => f.FolloweeId)
                .ToHashSetAsync();

            foreach (var u in userModels.Where(u => followedIds.Contains(u.Id)))
                u.IsFollowed = true;
        }

        return new PagedResult<GetUserSimpleModel>(
            userModels,
            pagedUsers.TotalItems,
            pagedUsers.Page,
            pagedUsers.PageSize);
    }

    public async Task SetUpAccountAsync(int userId, AccountSetupModel model)
    {
        var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.UserNotFound);

        user.AccountInitialized = true;
        user.DailyGoal = model.DailyGoal!.Value;
        await dbContext.SaveChangesAsync();
    }
}
