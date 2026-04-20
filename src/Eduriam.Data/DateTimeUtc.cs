namespace Eduriam.Data;

/// <summary>
/// UTC calendar dates for PostgreSQL <c>timestamptz</c>. Npgsql rejects <see cref="DateTimeKind.Local"/> parameters.
/// </summary>
public static class DateTimeUtc
{
    public static DateTime Today => DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);
}
