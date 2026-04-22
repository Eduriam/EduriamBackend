using Eduriam.Application.Models.Leaderboards;

namespace Eduriam.Application.Services;

public interface ILeagueLeaderboardService
{
    Task<UserLeaderboardModel?> GetMyLeaderboardAsync();
}
