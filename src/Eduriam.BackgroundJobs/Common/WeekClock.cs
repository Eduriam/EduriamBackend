namespace Eduriam.BackgroundJobs.Common;

internal static class WeekClock
{
    public static DateTime GetUpcomingMondayUtc(DateTime utcNow)
    {
        var daysUntilMonday = ((int)DayOfWeek.Monday - (int)utcNow.DayOfWeek + 7) % 7;
        if (daysUntilMonday == 0)
            daysUntilMonday = 7;
        return utcNow.Date.AddDays(daysUntilMonday);
    }
}
