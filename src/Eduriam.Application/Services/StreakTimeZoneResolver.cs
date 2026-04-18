namespace Eduriam.Application.Services;

internal static class StreakTimeZoneResolver
{
    public static TimeZoneInfo Resolve(string? streakTimeZoneId)
    {
        if (string.IsNullOrWhiteSpace(streakTimeZoneId))
            return TimeZoneInfo.Utc;

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(streakTimeZoneId.Trim());
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
        catch (InvalidTimeZoneException)
        {
            return TimeZoneInfo.Utc;
        }
    }
}
