using Eduriam.Application.Models.Users;
using Eduriam.Application.Models.Leaderboards;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class UserMapper
{
    [MapProperty(nameof(User.LastStreakLocalActivityDate), nameof(GetUserModel.LastSessionDate), Use = nameof(MapLastStreakToLastSessionApi))]
    [MapProperty(nameof(User.Avatar), nameof(GetUserModel.Avatar), Use = nameof(MapAvatarModel))]
    [MapProperty(nameof(User.Name), nameof(GetUserModel.Name))]
    [MapProperty(nameof(User.UserName), nameof(GetUserModel.Username))]
    [MapProperty(nameof(User.CurrentLeague), nameof(GetUserModel.League))]
    [MapperIgnoreTarget(nameof(GetUserModel.Role))]
    [MapperIgnoreTarget(nameof(GetUserModel.ActiveSubscription))]
    [MapperIgnoreTarget(nameof(GetUserModel.StreakFreezes))]
    public partial GetUserModel ToGetUserModel(User user);

    [MapProperty(nameof(User.Avatar), nameof(GetFollowerModel.Avatar), Use = nameof(MapAvatarModel))]
    [MapProperty(nameof(User.UserName), nameof(GetFollowerModel.Username))]
    [MapperIgnoreTarget(nameof(GetFollowerModel.IsFollowed))]
    public partial GetFollowerModel ToGetFollowerModel(User user);
    public partial IEnumerable<GetFollowerModel> ToGetFollowerModels(IEnumerable<User> users);

    [MapProperty(nameof(User.Avatar), nameof(GetUserSettingsModel.Avatar), Use = nameof(MapAvatarModel))]
    [MapProperty(nameof(User.UserName), nameof(GetUserSettingsModel.Username))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.ProductPreferences), nameof(GetUserSettingsModel.ProductPreferences))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.ThemeMode), nameof(GetUserSettingsModel.ThemeMode))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.Notifications), nameof(GetUserSettingsModel.NotificationPreferences))]
    [MapProperty(nameof(User.StreakTimeZoneId), nameof(GetUserSettingsModel.StreakTimeZoneId))]
    public partial GetUserSettingsModel ToGetUserSettingsModel(User user);

    [MapProperty(nameof(User.Avatar), nameof(ChangeUserSettingsModel.Avatar), Use = nameof(MapUpdateAvatarFromAvatar))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.ProductPreferences), nameof(ChangeUserSettingsModel.ProductPreferences))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.ThemeMode), nameof(ChangeUserSettingsModel.Theme))]
    [MapProperty(nameof(User.Preferences) + "." + nameof(Preferences.Notifications), nameof(ChangeUserSettingsModel.NotificationPreferences))]
    [MapProperty(nameof(User.UserName), nameof(ChangeUserSettingsModel.Username))]
    [MapProperty(nameof(User.StreakTimeZoneId), nameof(ChangeUserSettingsModel.StreakTimeZoneId))]
    public partial ChangeUserSettingsModel ToChangeUserSettingsModel(User user);

    [MapProperty(nameof(User.Avatar), nameof(GetUserSimpleModel.Avatar), Use = nameof(MapAvatarModel))]
    [MapProperty(nameof(User.UserName), nameof(GetUserSimpleModel.Username))]
    [MapperIgnoreTarget(nameof(GetUserSimpleModel.IsFollowed))]
    public partial GetUserSimpleModel ToGetUserSimpleModel(User user);
    public partial IEnumerable<GetUserSimpleModel> ToGetUserSimpleModels(IEnumerable<User> users);

    [MapProperty(nameof(User.Avatar), nameof(GetUserPublicProfileModel.Avatar), Use = nameof(MapAvatarModel))]
    [MapProperty(nameof(User.UserName), nameof(GetUserPublicProfileModel.Username))]
    [MapProperty(nameof(User.CurrentLeague), nameof(GetUserPublicProfileModel.League))]
    [MapperIgnoreTarget(nameof(GetUserPublicProfileModel.Followers))]
    [MapperIgnoreTarget(nameof(GetUserPublicProfileModel.Following))]
    [MapperIgnoreTarget(nameof(GetUserPublicProfileModel.IsFollowed))]
    [MapperIgnoreTarget(nameof(GetUserPublicProfileModel.Courses))]
    [MapperIgnoreTarget(nameof(GetUserPublicProfileModel.Achievements))]
    public partial GetUserPublicProfileModel ToGetUserPublicProfileModel(User user);

    public partial AvatarModel ToAvatarModel(Avatar avatar);

    public partial UpdateAvatarModel ToUpdateAvatarModel(Avatar avatar);

    public AvatarModel ToAvatarModelOrDefault(Avatar? avatar) => MapAvatarModel(avatar);

    public LeaderboardEntryModel ToLeaderboardEntryModel(TournamentGroupUser participant, int rank)
    {
        var user = participant.User;
        return new LeaderboardEntryModel
        {
            Id = user.Id.ToString(),
            Rank = rank,
            Name = user.Name,
            AvatarDefinition = ToAvatarModelOrDefault(user.Avatar),
            Xp = participant.Score,
        };
    }

    public partial ChangeUserCourseModel ToChangeUserCourseModel(UserProduct userProduct);

    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.Id), nameof(ProductCourseModel.Id))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.Name), nameof(ProductCourseModel.Name))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.ThumbnailUrl), nameof(ProductCourseModel.ThumbnailUrl), Use = nameof(NormalizeCourseThumbnailUrl))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.Category), nameof(ProductCourseModel.Category))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.LogoId), nameof(ProductCourseModel.LogoId))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.ShortDescription), nameof(ProductCourseModel.ShortDescription))]
    [MapProperty(nameof(UserProduct.Product) + "." + nameof(Product.Premium), nameof(ProductCourseModel.Premium))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.Enrolled))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.UserCertificate))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.Description))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.UpcomingLessonId))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.UserProgress))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.Prerequisites))]
    [MapperIgnoreTarget(nameof(ProductCourseModel.Chapters))]
    public partial ProductCourseModel ToProductCourseModel(UserProduct userProduct);
    public partial IEnumerable<ProductCourseModel> ToProductCourseModels(IEnumerable<UserProduct> userProducts);

    private static string NormalizeCourseThumbnailUrl(string? url) => url ?? string.Empty;

    private static DateTime? MapLastStreakToLastSessionApi(DateOnly? localDate) =>
        localDate is null ? null : DateTime.SpecifyKind(localDate.Value.ToDateTime(TimeOnly.MinValue), DateTimeKind.Utc);

    private AvatarModel MapAvatarModel(Avatar? source) =>
        source is null ? new AvatarModel() : ToAvatarModel(source);

    private UpdateAvatarModel MapUpdateAvatarFromAvatar(Avatar? source) =>
        source is null ? UpdateAvatarModel.FromShopDefaults() : ToUpdateAvatarModel(source);

    public partial SubscriptionModel ToSubscriptionModel(Subscription subscription);
}

