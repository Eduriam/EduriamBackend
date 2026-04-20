using Eduriam.BackgroundJobs.Common.Exceptions;
using Eduriam.BackgroundJobs.Features.Leagues;
using Eduriam.BackgroundJobs.Features.Streak;
using Eduriam.BackgroundJobs.Features.StudyReminders;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Eduriam.BackgroundJobs.Common;

internal sealed class JobDispatcher(
    TournamentJobHandler tournamentJobHandler,
    StreaksJobHandler streaksJobHandler,
    StudyRemindersJobHandler studyRemindersJobHandler,
    ILogger<JobDispatcher> logger)
{
    public Task DispatchAsync(string job, NpgsqlConnection connection, DateTime utcNow,
        CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Dispatching job {Job}", job);

        if (string.Equals(job, Constants.StreaksJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return streaksJobHandler.RunAsync(connection, cancellationToken);

        if (string.Equals(job, Constants.TournamentJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return tournamentJobHandler.RunTournamentsAsync(connection, utcNow, cancellationToken);

        if (string.Equals(job, Constants.StudyRemindersJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            return studyRemindersJobHandler.RunAsync(connection, utcNow, cancellationToken);

        throw new UnknownJobException(job);
    }
}
