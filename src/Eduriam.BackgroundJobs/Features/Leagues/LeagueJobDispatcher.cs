using Eduriam.BackgroundJobs.Common;
using Eduriam.BackgroundJobs.Common.Exceptions;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class LeagueJobDispatcher(LeagueTournamentJobHandler leagueTournamentJobHandler)
{
    public Task DispatchAsync(string job, NpgsqlConnection connection, DateTime utcNow)
    {
        if (string.Equals(job, Constants.TournamentJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return leagueTournamentJobHandler.RunTournamentsAsync(connection, utcNow);

        throw new UnknownJobException(job);
    }
}
