using Eduriam.Data.Enums;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal static class LeagueRules
{
    public static readonly int MinLeague = Enum.GetValues<LeagueType>().Min(x => (int)x);
    public static readonly int MaxLeague = Enum.GetValues<LeagueType>().Max(x => (int)x);
}
