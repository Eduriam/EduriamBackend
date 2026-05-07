using Eduriam.Application.Energy;
using Eduriam.Application.Exceptions;
using Eduriam.Application.Errors;
using Eduriam.Application.Identity;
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
    ICourseProgressComputation courseProgressComputation, IPushNotificationService pushNotificationService) : IUserService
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
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.Notifications)
            .FirstOrDefaultAsync(e => e.Id == userId)
                ?? throw new NotFoundException(ErrorCodes.Auth.UserNotFound);

        if (userToFollow.Followers.Any(f => f.Id == currentUser.Id))
            return;

        userToFollow.Followers.Add(currentUser);
        await dbContext.SaveChangesAsync();
        var shouldSendNotification = userToFollow.Preferences?.Notifications?.NewFollower ?? false;
        if (!shouldSendNotification)
            return;

        var followerName = string.IsNullOrWhiteSpace(currentUser.Name)
            ? currentUser.UserName ?? "Unknown user"
            : currentUser.Name;
        await pushNotificationService.SendNewFollowerNotificationAsync(userToFollow.Id, followerName);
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

        var now = DateTime.UtcNow;
        var energyChanged = UserEnergyPolicy.RefreshIfDue(user, now);
        if (UserEnergyPolicy.ClampEnergyForActivePremium(user, now))
            energyChanged = true;

        if (energyChanged)
            await dbContext.SaveChangesAsync();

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
        
        var activeSub = user.Subscriptions
            .Where(s =>
                s.PeriodStart <= now
                && s.PeriodEnd >= now
                && (s.Status == SubscriptionStatus.Active || s.Status == SubscriptionStatus.Trialing))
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

        var followedUserIds = await dbContext.Following
            .Where(f => f.FollowerId == userContext.UserId)
            .Select(f => f.FolloweeId)
            .ToHashSetAsync();

        foreach (var u in userModels.Where(u => followedUserIds.Contains(u.Id)))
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

    public async Task<GetUserSettingsModel> GetSettingsAsync()
    {
        var user = await dbContext.Users
            .Include(u => u.Avatar)
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.ProductPreferences)
            .Include(u => u.Preferences)
            .ThenInclude(p => p!.Notifications)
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

        if (!string.Equals(user.UserName, model.Username, StringComparison.Ordinal))
        {
            var setUserNameResult = await userManager.SetUserNameAsync(user, model.Username!);
            if (!setUserNameResult.Succeeded)
            {
                var identityCode = setUserNameResult.Errors.First().Code;
                if (identityCode == "DuplicateUserName")
                    throw new HandledException(ErrorCodes.Users.UsernameTaken);

                throw new HandledException(IdentityErrorMapper.ToAppErrorCode(identityCode));
            }
        }

        user.DailyGoal = model.DailyGoal!.Value;
        user.StreakTimeZoneId = model.StreakTimeZoneId;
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
            user.Preferences.Notifications.LeaderboardStatus = model.NotificationPreferences.LeaderboardStatus;
            user.Preferences.Notifications.NewFollower = model.NotificationPreferences.NewFollower;
            user.Preferences.Notifications.StreakFreezeUsed = model.NotificationPreferences.StreakFreezeUsed;
            user.Preferences.Notifications.SmartStudyReminderEnabled = model.NotificationPreferences.SmartStudyReminderEnabled;
        }   

        void UpdateAvatar()
        {
            model.Avatar ??= UpdateAvatarModel.FromShopDefaults();

            user.Avatar ??= new Avatar { UserId = user.Id };
            user.Avatar.UserId = user.Id;
            var m = model.Avatar!;
            var a = user.Avatar;
            a.Accessories = m.Accessories ?? a.Accessories;
            a.BackgroundColor = m.BackgroundColor ?? a.BackgroundColor;
            a.Beard = m.Beard ?? a.Beard;
            a.BeardColor = m.BeardColor ?? a.BeardColor;
            a.EyeColor = m.EyeColor ?? a.EyeColor;
            a.Eyes = m.Eyes ?? a.Eyes;
            a.Expression = m.Expression ?? a.Expression;
            a.GlassesColor = m.GlassesColor ?? a.GlassesColor;
            a.Hair = m.Hair ?? a.Hair;
            a.HairColor = m.HairColor ?? a.HairColor;
            a.Headwear = m.Headwear ?? a.Headwear;
            a.Clothing = m.Clothing ?? a.Clothing;
            a.SkinColor = m.SkinColor ?? a.SkinColor;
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

        if (patch.StreakTimeZoneId.HasValue)
            model.StreakTimeZoneId = string.IsNullOrWhiteSpace(patch.StreakTimeZoneId.Value) ? null : patch.StreakTimeZoneId.Value.Trim();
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
        if (patch.StreakFreezeUsed.HasValue)
            model.StreakFreezeUsed = patch.StreakFreezeUsed.Value ?? false;
        if (patch.LeaderboardStatus.HasValue)
            model.LeaderboardStatus = patch.LeaderboardStatus.Value ?? false;
        if (patch.NewFollower.HasValue)
            model.NewFollower = patch.NewFollower.Value ?? false;
        if (patch.SmartStudyReminderEnabled.HasValue)
            model.SmartStudyReminderEnabled = patch.SmartStudyReminderEnabled.Value ?? false;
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
        var query = dbContext.Users
            .AsNoTracking()
            .Include(u => u.Avatar)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.SearchName))
        {
            var term = filter.SearchName;
            query = query.Where(u =>
                (u.Name != null && u.Name.ToLower().Contains(term.ToLower()))
                || (u.UserName != null && u.UserName.ToLower().Contains(term.ToLower())));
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
        user.CurrentLeague ??= LeagueType.Iron;
        await dbContext.SaveChangesAsync();
    }
}
