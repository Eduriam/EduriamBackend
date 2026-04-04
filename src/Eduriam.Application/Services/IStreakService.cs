namespace Eduriam.Application.Services;

public interface IStreakService
{
    Task<IReadOnlyList<int>> ApplyAfterStudySessionCompletedAsync(int userId);
}
