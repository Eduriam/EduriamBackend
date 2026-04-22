using Eduriam.Application.Models.Leaderboards;

namespace Eduriam.Application.Leagues;

public static class LeagueLeaderboardZones
{
    public static LeaderboardZonesModel Compute(int userCount)
    {
        var p = LeagueTournamentBracketConstants.PromotionSlots;
        var d = LeagueTournamentBracketConstants.DemotionSlots;
        var n = userCount;

        return new LeaderboardZonesModel
        {
            PromotionZoneEndIndex = n == 0 ? -1 : Math.Min(p, n) - 1,
            DemotionZoneStartIndex = n == 0 ? 0 : Math.Min(Math.Max(p, n - d), n - 1),
        };
    }
}
