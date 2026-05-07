namespace Eduriam.Application.Services;

public interface IInternalAuthService
{
    Task<string> AuthenticateAsync(string clientId, string clientSecret);
}
