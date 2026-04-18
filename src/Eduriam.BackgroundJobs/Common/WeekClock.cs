namespace Eduriam.BackgroundJobs.Common;

internal static class WeekClock
{
    public static DateTime GetUpcomingMondayUtc(DateTime utcNow, TimeZoneInfo timeZone)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(utcNow, timeZone);
        var localDate = local.Date;
        var daysUntilMonday = ((int)DayOfWeek.Monday - (int)localDate.DayOfWeek + 7) % 7;
        if (daysUntilMonday == 0)
            daysUntilMonday = 7;
        var targetLocalDate = localDate.AddDays(daysUntilMonday);
        var mondayMidnightLocal = new DateTime(
            targetLocalDate.Year,
            targetLocalDate.Month,
            targetLocalDate.Day,
            0,
            0,
            0,
            DateTimeKind.Unspecified);
        return TimeZoneInfo.ConvertTimeToUtc(mondayMidnightLocal, timeZone);
    }
}
