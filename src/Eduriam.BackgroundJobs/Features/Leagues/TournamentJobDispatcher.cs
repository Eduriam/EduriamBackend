using Eduriam.BackgroundJobs.Common;
using Eduriam.BackgroundJobs.Common.Exceptions;
using Npgsql;

namespace Eduriam.BackgroundJobs.Features.Leagues;

internal sealed class TournamentJobDispatcher(TournamentJobHandler tournamentJobHandler)
{
    public Task<TournamentSettlementPayload?> DispatchAsync(string job, NpgsqlConnection connection, DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        if (string.Equals(job, Constants.TournamentJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return tournamentJobHandler.RunTournamentsAsync(connection, utcNow, cancellationToken);

        throw new UnknownJobException(job);
    }
}
