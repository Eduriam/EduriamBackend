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

        switch (job)
        {
            case Constants.StreaksJobsPathSegment:
                return streaksJobHandler.RunAsync(connection, cancellationToken);
            case Constants.TournamentJobsPathSegment:
                return tournamentJobHandler.RunAsync(connection, utcNow, cancellationToken);
            case Constants.StudyRemindersJobsPathSegment:
                return studyRemindersJobHandler.RunAsync(connection, utcNow, cancellationToken);
        }

        throw new UnknownJobException(job);
    }
}
