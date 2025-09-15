using Eduriam.Data.Entities;

namespace Eduriam.Application.Services.Contracts
{
    public interface IJwtService
    {
        string CreateAccessToken(User user, IList<string> roles);
        string CreateRefreshToken();
    }
}