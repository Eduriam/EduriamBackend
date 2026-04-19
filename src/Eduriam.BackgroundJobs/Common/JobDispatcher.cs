using Eduriam.BackgroundJobs.Common.Exceptions;
using Eduriam.BackgroundJobs.Features.Leagues;
using Eduriam.BackgroundJobs.Features.Streak;
using Npgsql;

namespace Eduriam.BackgroundJobs.Common;

internal sealed class JobDispatcher(TournamentJobHandler tournamentJobHandler)
{
    public Task DispatchAsync(string job, NpgsqlConnection connection, DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(job, Constants.StreaksJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return StreaksJobHandler.RunAsync(connection, cancellationToken);

        if (string.Equals(job, Constants.TournamentJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return tournamentJobHandler.RunTournamentsAsync(connection, utcNow, cancellationToken);

        throw new UnknownJobException(job);
    }
}
