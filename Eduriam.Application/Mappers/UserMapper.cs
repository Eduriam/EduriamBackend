using Eduriam.Application.Models.Users;
using Eduriam.Data.Entities;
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

    [MapperIgnoreTarget(nameof(GetFollowerModel.Username))]
    [MapperIgnoreTarget(nameof(GetFollowerModel.IsFollowed))]
    public partial GetFollowerModel ToGetFollowerModel(User user);
    public partial IEnumerable<GetFollowerModel> ToGetFollowerModels(IEnumerable<User> users);

    [MapperIgnoreTarget(nameof(GetUserSettingsModel.Username))]
    public partial GetUserSettingsModel ToGetUserSettingsModel(User user);

    [MapperIgnoreTarget(nameof(GetUserBriefModel.Username))]
    [MapperIgnoreTarget(nameof(GetUserBriefModel.IsFollowed))]
    public partial GetUserBriefModel ToGetUserBriefModel(User user);
    public partial IEnumerable<GetUserBriefModel> ToGetUserBriefModels(IEnumerable<User> users);

    [MapProperty(nameof(User.Followers) + "." + nameof(ICollection<User>.Count), nameof(GetUserPublicModel.Followers))]
    [MapProperty(nameof(User.Following) + "." + nameof(ICollection<User>.Count), nameof(GetUserPublicModel.Following))]
    [MapperIgnoreTarget(nameof(GetUserPublicModel.Username))]
    [MapperIgnoreTarget(nameof(GetUserPublicModel.IsFollowed))]
    [MapperIgnoreTarget(nameof(GetUserPublicModel.Level))]
    public partial GetUserPublicModel ToGetUserPublicModel(User user);
}

