namespace Eduriam.Application.Options;

public class NoticeOptions
{
    public const string SectionName = "Notices";

    public int FreeTrialIntervalDays { get; set; } = 2;
    public int[] TrialEndNoticeDays { get; set; } = [3, 1];
}
