namespace Eduriam.BackgroundJobs.Features.StudyReminders;

internal sealed class StudyRemindersSettings
{
    public int RecentSessionsCount { get; init; }
    public int ReminderLeadMinutes { get; init; }
    public int SystemDisableAfterInactiveDays { get; init; }
    public string FirebaseAppName { get; init; } = default!;
    public string FirebaseServiceAccountJson { get; init; } = default!;
}
