namespace Eduriam.Application.Services;

public interface ILeagueProgressService
{
    Task TrackSessionCompletedAsync(int userId, int scoreDelta);
}
