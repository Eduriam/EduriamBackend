using Eduriam.Data.Entities;

namespace Eduriam.Application.Services;

public interface IJwtService
{
    string CreateAccessToken(User user, List<string> roles);
    string CreateRefreshToken();
}