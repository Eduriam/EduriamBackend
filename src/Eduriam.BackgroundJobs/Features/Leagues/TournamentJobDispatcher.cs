using Eduriam.BackgroundJobs.Common;
using Eduriam.BackgroundJobs.Common.Exceptions;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentJobDispatcher(TournamentJobHandler tournamentJobHandler)
{
    public Task DispatchAsync(string job, NpgsqlConnection connection, DateTime utcNow)
    {
        if (string.Equals(job, Constants.TournamentJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return tournamentJobHandler.RunTournamentsAsync(connection, utcNow);

        throw new UnknownJobException(job);
    }
}
