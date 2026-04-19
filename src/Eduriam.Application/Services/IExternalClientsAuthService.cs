using Eduriam.Data.Enums;

namespace Eduriam.Application.Services;

public interface IExternalClientsAuthService
{
    Task<string> AuthenticateAsync(string clientId, string clientSecret, ExternalClientType clientType);
}
