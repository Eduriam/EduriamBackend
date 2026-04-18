using Npgsql;
using Eduriam.BackgroundJobs.Common.Exceptions;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class LeagueJobDispatcher(LeagueTournamentJobHandler leagueTournamentJobHandler, TournamentJobsSettings tournamentJobs)
{
    public Task DispatchAsync(string job, NpgsqlConnection connection, DateTime utcNow)
    {
        return job switch
        {
            var x when string.Equals(x, tournamentJobs.ProvisionJob, StringComparison.OrdinalIgnoreCase)
                => leagueTournamentJobHandler.ProvisionTournamentAsync(connection, utcNow),
            var x when string.Equals(x, tournamentJobs.CloseJob, StringComparison.OrdinalIgnoreCase)
                => leagueTournamentJobHandler.CloseTournamentAsync(connection, utcNow),
            _ => throw new UnknownJobException(job),
        };
    }
}
