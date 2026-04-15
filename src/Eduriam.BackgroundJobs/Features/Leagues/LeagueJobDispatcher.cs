using Npgsql;
using Eduriam.BackgroundJobs.Common.Exceptions;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class LeagueJobDispatcher(LeagueTournamentJobHandler leagueTournamentJobHandler, LeagueSchedulerJobs leagueSchedulerJobs)
{
    public Task DispatchAsync(string job, NpgsqlConnection connection, DateTime utcNow)
    {
        return job switch
        {
            var x when string.Equals(x, leagueSchedulerJobs.ProvisionJob, StringComparison.OrdinalIgnoreCase)
                => leagueTournamentJobHandler.ProvisionTournamentAsync(connection, utcNow),
            var x when string.Equals(x, leagueSchedulerJobs.CloseJob, StringComparison.OrdinalIgnoreCase)
                => leagueTournamentJobHandler.CloseTournamentAsync(connection, utcNow),
            _ => throw new UnknownJobException(job),
        };
    }
}
