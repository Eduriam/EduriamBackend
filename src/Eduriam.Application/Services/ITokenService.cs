using Eduriam.Application.Models.Users;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface ITokenService
{
    string HashToken(string token);
    Task<AuthResponseModel> BuildAuthResponseAsync(User user, Guid? familyId = null);
}
