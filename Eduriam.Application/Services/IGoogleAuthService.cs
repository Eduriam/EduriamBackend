using Eduriam.Application.Models.Auth;
using Eduriam.Application.Models.Users;

namespace Eduriam.Application.Services;

public interface IGoogleAuthService
{
    Task<GoogleAuthUrlResponseModel> GetAuthorizationUrlAsync();
    Task<string> HandleCallbackAsync(string code, string state);
    Task<AuthUserResponseModel> ExchangeAuthCodeAsync(string code);
}
