using Eduriam.Application.Models.Users;
using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface ITokenService
{
    string HashToken(string token);
    string CreateAndSaveRefreshToken(User user);
    Task<AuthUserResponseModel> BuildAuthResponseAsync(User user);
}
