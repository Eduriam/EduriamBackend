namespace Eduriam.Application.Services;

public interface IUserChestService
{
    Task OpenAsync(int userChestId);
    Task DoubleAsync(int userChestId);
}

