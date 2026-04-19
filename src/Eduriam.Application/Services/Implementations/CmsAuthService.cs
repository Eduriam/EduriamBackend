using Eduriam.Data.Enums;

namespace Eduriam.Application.Services.Implementations;

public sealed class CmsAuthService(IExternalClientsAuthService externalClientsAuth) : ICmsAuthService
{
    public Task<string> AuthenticateAsync(string clientId, string clientSecret) =>
        externalClientsAuth.AuthenticateAsync(clientId, clientSecret, ExternalClientType.Cms);
}
