using System.Xml;

namespace Eduriam.Application.Leagues;

public static class LeagueLeaderboardTimeLeft
{
    public static string Format(DateTime utcNow, DateTime tournamentStartsAtUtc, int activeWeekDurationHours)
    {
        var endUtc = tournamentStartsAtUtc + TimeSpan.FromHours(activeWeekDurationHours);
        var remaining = endUtc - utcNow;

        if (remaining < TimeSpan.Zero)
            remaining = TimeSpan.Zero;

        return XmlConvert.ToString(remaining);
    }
}
