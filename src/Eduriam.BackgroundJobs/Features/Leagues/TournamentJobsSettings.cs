namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentJobsSettings
{
    public string ProvisionJob { get; init; } = default!;
    public string CloseJob { get; init; } = default!;
}
