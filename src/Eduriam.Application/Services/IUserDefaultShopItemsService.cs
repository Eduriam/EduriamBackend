namespace Eduriam.Application.Services;

public interface IUserDefaultShopItemsService
{
    Task GrantDefaultsAsync(int userId);
}
