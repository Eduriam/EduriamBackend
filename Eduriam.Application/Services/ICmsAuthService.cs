namespace Eduriam.Application.Services;

public interface ICmsAuthService
{
    Task<string> AuthenticateAsync(string clientId, string clientSecret);
}
