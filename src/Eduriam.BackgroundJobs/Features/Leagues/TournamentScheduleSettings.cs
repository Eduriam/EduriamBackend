namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentScheduleSettings
{
    public string TimeZoneId { get; init; } = default!;
    public TimeZoneInfo TimeZone { get; init; } = default!;
    public int ActiveWeekDurationHours { get; init; } = 164;
    public int LeaderboardRiskNotificationOffsetHours { get; init; } = 26;
    public int LeaderboardRiskNotificationWindowHours { get; init; } = 1;
}
