using System.Xml;

namespace Eduriam.Application.Leagues;

public static class LeagueLeaderboardTimeLeft
{
    public static string Format(DateTime utcNow, DateTime tournamentStartsAtUtc)
    {
        var endUtc = tournamentStartsAtUtc + LeagueTournamentBracketConstants.ActiveWeekDuration;
        var remaining = endUtc - utcNow;

        if (remaining < TimeSpan.Zero)
            remaining = TimeSpan.Zero;

        return XmlConvert.ToString(remaining);
    }
}
