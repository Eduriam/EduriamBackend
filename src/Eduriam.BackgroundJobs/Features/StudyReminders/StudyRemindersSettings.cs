namespace Eduriam.BackgroundJobs.Features.StudyReminders;

internal sealed class StudyRemindersSettings
{
    public int RecentSessionsCount { get; init; }
    public string FirebaseServiceAccountJson { get; init; } = default!;
}
