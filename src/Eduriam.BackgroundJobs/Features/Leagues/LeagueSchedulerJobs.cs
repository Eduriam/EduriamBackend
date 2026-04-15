namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class LeagueSchedulerJobs
{
    public string ProvisionJob { get; init; } = default!;
    public string CloseJob { get; init; } = default!;
}
