using Eduriam.Application.Models.Users;

namespace Eduriam.Application.Services;

public interface IDeviceTokenService
{
    Task RegisterAsync(RegisterDeviceTokenModel model);
    Task UnregisterAsync(RegisterDeviceTokenModel model);
}
