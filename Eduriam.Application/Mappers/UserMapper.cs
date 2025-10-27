using Eduriam.Application.Models.Users;
using Eduriam.Data.Entities;
using Riok.Mapperly.Abstractions;

namespace Eduriam.Application.Mappers;

[Mapper]
public partial class UserMapper
{
    [MapProperty(nameof(User.Identifier), nameof(GetUserModel.Name))]
    [MapProperty(nameof(User.UserName), nameof(GetUserModel.Username))]
    public partial GetUserModel ToGetUserModel(User user);
}

