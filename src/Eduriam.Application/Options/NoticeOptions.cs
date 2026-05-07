namespace Eduriam.Application.Options;

public class NoticeOptions
{
    public const string SectionName = "Notices";

    public int FreeTrialIntervalDays { get; set; }
    public int FreeTrialActivationDelayMinutes { get; set; }
    public int[] TrialEndNoticeDays { get; set; } = default!;
}
