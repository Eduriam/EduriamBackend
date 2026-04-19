using Eduriam.Data.Enums;

namespace Eduriam.Application.Services.Implementations;

public sealed class InternalAuthService(IExternalClientsAuthService externalClientsAuth) : IInternalAuthService
{
    public Task<string> AuthenticateAsync(string clientId, string clientSecret) =>
        externalClientsAuth.AuthenticateAsync(clientId, clientSecret, ExternalClientType.Internal);
}
