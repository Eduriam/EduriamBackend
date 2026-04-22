using Eduriam.Data.Enums;

namespace Eduriam.Application.Models.Leaderboards;

public class UserLeaderboardModel
{
    public LeagueType CurrentLeague { get; set; }
    public string TimeLeft { get; set; } = default!;
    public LeaderboardZonesModel Zones { get; set; } = new();
    public IReadOnlyList<LeaderboardEntryModel> Users { get; set; } = [];
}
