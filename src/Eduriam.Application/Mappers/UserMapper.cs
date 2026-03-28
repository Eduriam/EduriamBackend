using Eduriam.Application.Models.Users;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class UserMapper
{
    [MapProperty(nameof(User.Name), nameof(GetUserModel.Name))]
    [MapProperty(nameof(User.UserName), nameof(GetUserModel.Username))]
    [MapperIgnoreTarget(nameof(GetUserModel.Role))]
    [MapperIgnoreTarget(nameof(GetUserModel.ActiveSubscription))]
    public partial GetUserModel ToGetUserModel(User user);

    [MapProperty(nameof(User.UserName), nameof(GetUserModel.Username))]
    [MapperIgnoreTarget(nameof(GetFollowerModel.IsFollowed))]
    public partial GetFollowerModel ToGetFollowerModel(User user);
    public partial IEnumerable<GetFollowerModel> ToGetFollowerModels(IEnumerable<User> users);

    [MapProperty(nameof(User.Avatar), nameof(GetUserSettingsModel.AvatarDefinition))]
    [MapProperty(nameof(User.UserName), nameof(GetUserSettingsModel.Username))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.Courses), nameof(GetUserSettingsModel.CoursePreferences))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.ThemeMode), nameof(GetUserSettingsModel.ThemeMode))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.Notifications), nameof(GetUserSettingsModel.NotificationPreferences))]
    public partial GetUserSettingsModel ToGetUserSettingsModel(User user);

    [MapProperty(nameof(User.Avatar), nameof(ChangeUserSettingsModel.Avatar))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.Courses), nameof(ChangeUserSettingsModel.CoursePreferences))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.ThemeMode), nameof(ChangeUserSettingsModel.Theme))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.Notifications), nameof(ChangeUserSettingsModel.NotificationPreferences))]
    [MapProperty(nameof(User.UserName), nameof(ChangeUserSettingsModel.Username))]
    public partial ChangeUserSettingsModel ToChangeUserSettingsModel(User user);

    [MapProperty(nameof(User.UserName), nameof(GetUserBriefModel.Username))]
    [MapperIgnoreTarget(nameof(GetUserBriefModel.IsFollowed))]
    public partial GetUserBriefModel ToGetUserBriefModel(User user);
    public partial IEnumerable<GetUserBriefModel> ToGetUserBriefModels(IEnumerable<User> users);

    [MapProperty(nameof(User.Followers) + "." + nameof(ICollection<User>.Count), nameof(GetUserPublicModel.Followers))]
    [MapProperty(nameof(User.Following) + "." + nameof(ICollection<User>.Count), nameof(GetUserPublicModel.Following))]
    [MapperIgnoreTarget(nameof(GetUserPublicModel.Username))]
    [MapperIgnoreTarget(nameof(GetUserPublicModel.IsFollowed))]
    [MapperIgnoreTarget(nameof(GetUserPublicModel.Level))]
    public partial GetUserPublicModel ToGetUserPublicModel(User user);

    public partial AvatarModel ToAvatarModel(Avatar avatar);

    public partial ChangeUserCourseModel ToChangeUserCourseModel(UserCourse userCourse);

    [MapProperty(nameof(UserCourse.Course) + "." + nameof(Course.Id), nameof(GetUserCourseModel.Id))]
    [MapProperty(nameof(UserCourse.Course) + "." + nameof(Course.Name), nameof(GetUserCourseModel.Name))]
    public partial GetUserCourseModel ToGetUserCourseModel(UserCourse userCourse);
    public partial IEnumerable<GetUserCourseModel> ToGetUserCourseModels(IEnumerable<UserCourse> userCourses);
}

