using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Courses;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Users;
using Eduriam.Application.Models.Users.Patch;
using Eduriam.Data;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Extensions;
using Eduriam.Data.Filters;
using Eduriam.Data.Identity;
using Eduriam.Data.Results;
using FluentValidation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Eduriam.Application.Services.Implementations;

public class UserService(AppDbContext dbContext, ICurrentUserContext userContext, UserManager<User> userManager,
    UserMapper userMapper, AchievementMapper achievementMapper, IValidator<ChangeUserSettingsModel> settingsValidator,
    IValidator<ChangeUserCourseModel> changeUserCourseValidator, INoticeService noticeService,
    ICourseProgressComputation courseProgressComputation) : IUserService
{
    public async Task FollowUserAsync(int userId)
    {
        if (userId == userContext.UserId)
            throw new HandledException(ErrorCodes.Users.CannotFollowYourself);

        var currentUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var userToFollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        if (userToFollow.Followers.Any(f => f.Id == currentUser.Id))
            return;

        userToFollow.Followers.Add(currentUser);
        await dbContext.SaveChangesAsync();
    }

    public async Task UnfollowUserAsync(int userId)
    {
        var currentUser = await dbContext.Users
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var userToUnfollow = await dbContext.Users
            .Include(u => u.Followers)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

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
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        await ResetStreakAsync(user);

        var userModel = userMapper.ToGetUserModel(user);
        userModel.StreakFreezes = await dbContext.UserShopItems
            .CountAsync(i => i.UserId == user.Id && i.ConsumedAt == null && i.ShopItem.Type == ShopItemType.StreakFreeze);
        try
        {
            userModel.Role = UserRoleMapping.MapPrimaryRole(await userManager.GetRolesAsync(user));
        }
        catch (InvalidOperationException)
        {
            throw new InternalServerErrorException();
        }
        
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
            .Include(u => u.UserProducts)
            .ThenInclude(up => up.Product)
            .FirstOrDefaultAsync(u => u.Id == userId)
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var followersCount = await dbContext.Following.CountAsync(f => f.FolloweeId == userId);
        var followingCount = await dbContext.Following.CountAsync(f => f.FollowerId == userId);

        var model = userMapper.ToGetUserPublicProfileModel(user);
        model.Followers = followersCount;
        model.Following = followingCount;
        model.IsFollowed = await dbContext.Following.AnyAsync(f =>
            f.FollowerId == userContext.UserId && f.FolloweeId == userId);

        var enrollments = user.UserProducts
            .Where(up => up.Product.Type == ProductType.Course)
            .OrderBy(up => up.ProductId)
            .ToList();
        var courseModels = userMapper.ToProductCourseModels(enrollments).ToList();
        await PopulateUserCourseModelsAsync(userId, enrollments, courseModels);
        model.Courses = courseModels;

        var achievements = await dbContext.Achievements
            .AsNoTracking()
            .Include(a => a.Levels)
            .OrderBy(a => a.Id)
            .ToListAsync();
        var userRows = await dbContext.UserAchievements
            .AsNoTracking()
            .Include(ua => ua.HighestAchievementLevel)
            .Where(ua => ua.UserId == userId)
            .ToDictionaryAsync(ua => ua.AchievementId);
        model.Achievements = achievements
            .Select(a =>
            {
                userRows.TryGetValue(a.Id, out var ua);
                var levels = a.Levels.OrderBy(l => l.LevelOrder).ToList();
                return achievementMapper.ToUserAchievementModel(a, levels, ua);
            })
            .ToList();

        return model;
    }

    public async Task<IEnumerable<GetFollowerModel>> GetFollowingAsync(int userId)
    {
        var user = await dbContext.Users
            .Include(u => u.Following)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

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
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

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
        IReadOnlyList<UserProduct> enrollments,
        List<ProductCourseModel> models)
    {
        if (models.Count != enrollments.Count)
            throw new ArgumentException("Models and enrollments must align.", nameof(models));

        var courseIds = enrollments.Select(e => e.ProductId).Distinct().ToList();
        var lessonTotals = await courseProgressComputation.GetLessonCountsByCourseAsync(courseIds);
        var completedByCourse = await courseProgressComputation.GetCompletedLessonCountsByUserAndCoursesAsync(userId, courseIds);

        var prereqRows = await dbContext.ProductPrerequisites
            .AsNoTracking()
            .Where(cp => courseIds.Contains(cp.ProductId))
            .Select(cp => new { cp.ProductId, PrereqId = cp.PrerequisiteProductId, PrereqName = cp.PrerequisiteProduct.Name })
            .ToListAsync();

        var prereqByCourseId = prereqRows
            .GroupBy(r => r.ProductId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var prereqCourseIds = prereqRows.Select(r => r.PrereqId).Distinct().ToList();
        var completedAtByPrereqCourseId = prereqCourseIds.Count == 0
            ? new Dictionary<int, DateTime?>()
            : await dbContext.UserProducts
                .AsNoTracking()
                .Where(up => up.UserId == userId && up.Product.Type == ProductType.Course && prereqCourseIds.Contains(up.ProductId))
                .Select(up => new { CourseId = up.ProductId, up.CompletedAt })
                .ToDictionaryAsync(x => x.CourseId, x => x.CompletedAt);

        for (var i = 0; i < models.Count; i++)
        {
            var uc = enrollments[i];
            var courseId = uc.ProductId;
            var total = lessonTotals.GetValueOrDefault(courseId);
            var done = completedByCourse.GetValueOrDefault(courseId);
            models[i].UserProgress = CourseProgressMath.ToProgressPercent(done, total);

            if (prereqByCourseId.TryGetValue(courseId, out var rows) && rows.Count > 0)
            {
                models[i].Prerequisites = rows
                    .OrderBy(r => r.PrereqId)
                    .Select(r => new PreRequisiteModel
                    {
                        Id = r.PrereqId,
                        ProductName = r.PrereqName,
                        CompletedAt = completedAtByPrereqCourseId.GetValueOrDefault(r.PrereqId),
                    })
                    .ToList();
            }
        }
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
                ?? throw new HandledException(ErrorCodes.Auth.UserNotFound);

        return userMapper.ToGetUserSettingsModel(user);
    }

    public async Task<GetUserSettingsModel> ChangeSettingsAsync(ChangeUserSettingsPatchModel patch)
    {
        var user = await dbContext.Users
            .Include(u => u.Avatar)
            .Include(u => u.Preferences)
            .ThenInclude(u => u!.ProductPreferences)
            .Include(u => u.Preferences)
            .ThenInclude(u => u!.Notifications)
            .FirstOrDefaultAsync(u => u.Id == userContext.UserId)
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        var model = userMapper.ToChangeUserSettingsModel(user);

        try
        {
            ApplySettingsPatch(patch, model);
        }
        catch (InvalidOperationException)
        {
            throw new HandledException(ErrorCodes.Common.ValidationFailed);
        }

        var validationResult = await settingsValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            throw new HandledException(ErrorCodes.Common.ValidationFailed);
        }

        user.Name = model.Name!;
        user.UserName = model.Username;
        user.DailyGoal = model.DailyGoal!.Value;
        user.Preferences ??= new Preferences();

        user.Preferences.ThemeMode = model.Theme ?? ThemeMode.System;

        UpdateProductPreferences();
        UpdateNotifications();
        UpdateAvatar();

        await dbContext.SaveChangesAsync();
        return userMapper.ToGetUserSettingsModel(user);

        void UpdateProductPreferences()
        {
            model.ProductPreferences ??= new ProductPreferencesModel();

            user.Preferences.ProductPreferences ??= new ProductPreferences();
            user.Preferences.ProductPreferences.AreaOfInterest = model.ProductPreferences.AreaOfInterest;
            user.Preferences.ProductPreferences.CodingExperience = model.ProductPreferences.CodingExperience;
            user.Preferences.ProductPreferences.UserGoal = model.ProductPreferences.UserGoal;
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

    private static void ApplySettingsPatch(ChangeUserSettingsPatchModel patch, ChangeUserSettingsModel model)
    {
        if (patch.Name.HasValue)
        {
            if (patch.Name.Value is null)
                throw new InvalidOperationException("Name cannot be cleared.");

            model.Name = patch.Name.Value;
        }

        if (patch.Username.HasValue)
        {
            if (patch.Username.Value is null)
                throw new InvalidOperationException("Username cannot be cleared.");

            model.Username = patch.Username.Value;
        }

        if (patch.DailyGoal.HasValue)
        {
            if (patch.DailyGoal.Value is null)
                throw new InvalidOperationException("DailyGoal cannot be cleared.");

            model.DailyGoal = patch.DailyGoal.Value;
        }

        if (patch.Theme.HasValue)
            model.Theme = patch.Theme.Value;

        if (patch.ProductPreferences.HasValue)
        {
            if (patch.ProductPreferences.Value is null)
            {
                model.ProductPreferences = null;
            }
            else
            {
                model.ProductPreferences ??= new ProductPreferencesModel();
                ApplyProductPreferencesPatch(patch.ProductPreferences.Value, model.ProductPreferences);
            }
        }

        if (patch.NotificationPreferences.HasValue)
        {
            if (patch.NotificationPreferences.Value is null)
            {
                model.NotificationPreferences = null;
            }
            else
            {
                model.NotificationPreferences ??= new NotificationPreferencesModel();
                ApplyNotificationPreferencesPatch(patch.NotificationPreferences.Value, model.NotificationPreferences);
            }
        }

        if (patch.Avatar.HasValue)
        {
            if (patch.Avatar.Value is null)
            {
                model.Avatar = null;
            }
            else
            {
                model.Avatar ??= new UpdateAvatarModel();
                ApplyAvatarPatch(patch.Avatar.Value, model.Avatar);
            }
        }
    }

    private static void ApplyProductPreferencesPatch(ProductPreferencesPatchModel patch, ProductPreferencesModel model)
    {
        if (patch.AreaOfInterest.HasValue)
            model.AreaOfInterest = patch.AreaOfInterest.Value;
        if (patch.CodingExperience.HasValue)
            model.CodingExperience = patch.CodingExperience.Value;
        if (patch.UserGoal.HasValue)
            model.UserGoal = patch.UserGoal.Value;
    }

    private static void ApplyNotificationPreferencesPatch(NotificationPreferencesPatchModel patch, NotificationPreferencesModel model)
    {
        if (patch.DailyPractice.HasValue)
            model.DailyPractice = patch.DailyPractice.Value ?? false;
        if (patch.StreakFreezeUsed.HasValue)
            model.StreakFreezeUsed = patch.StreakFreezeUsed.Value ?? false;
        if (patch.LeaderboardStatus.HasValue)
            model.LeaderboardStatus = patch.LeaderboardStatus.Value ?? false;
        if (patch.NewFollower.HasValue)
            model.NewFollower = patch.NewFollower.Value ?? false;
        if (patch.FriendActivity.HasValue)
            model.FriendActivity = patch.FriendActivity.Value ?? false;
    }

    private static void ApplyAvatarPatch(UpdateAvatarPatchModel patch, UpdateAvatarModel model)
    {
        if (patch.SkinColor.HasValue)
            model.SkinColor = patch.SkinColor.Value;
        if (patch.Eyes.HasValue)
            model.Eyes = patch.Eyes.Value;
        if (patch.EyeColor.HasValue)
            model.EyeColor = patch.EyeColor.Value;
        if (patch.Expression.HasValue)
            model.Expression = patch.Expression.Value;
        if (patch.Hair.HasValue)
            model.Hair = patch.Hair.Value;
        if (patch.HairColor.HasValue)
            model.HairColor = patch.HairColor.Value;
        if (patch.Accessories.HasValue)
            model.Accessories = patch.Accessories.Value;
        if (patch.GlassesColor.HasValue)
            model.GlassesColor = patch.GlassesColor.Value;
        if (patch.Beard.HasValue)
            model.Beard = patch.Beard.Value;
        if (patch.BeardColor.HasValue)
            model.BeardColor = patch.BeardColor.Value;
        if (patch.Headwear.HasValue)
            model.Headwear = patch.Headwear.Value;
        if (patch.Clothing.HasValue)
            model.Clothing = patch.Clothing.Value;
        if (patch.BackgroundColor.HasValue)
            model.BackgroundColor = patch.BackgroundColor.Value;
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
            ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        user.AccountInitialized = true;
        user.DailyGoal = model.DailyGoal!.Value;
        await dbContext.SaveChangesAsync();
    }
}
