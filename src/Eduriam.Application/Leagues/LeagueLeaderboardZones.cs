using Eduriam.Application.Models.Leaderboards;
using Eduriam.Application.Options;
using Eduriam.Data.Enums;

namespace Eduriam.Application.Leagues;

public static class LeagueLeaderboardZones
{
    public static LeaderboardZonesModel Compute(int userCount, LeagueType league, LeagueTournamentOptions options)
    {
        var p = options.GetPromotionSlots(league);
        var d = options.GetDemotionSlots(league);
        var n = userCount;

        return new LeaderboardZonesModel
        {
            PromotionZoneEndIndex = n == 0 || p <= 0 ? -1 : Math.Min(p, n) - 1,
            DemotionZoneStartIndex = n == 0 || d <= 0 ? -1 : Math.Max(n - Math.Min(d, n), 0),
        };
    }
}
