using Google.Cloud.Functions.Framework;
using Microsoft.AspNetCore.Http;
using Eduriam.BackgroundJobs.Common;
using Eduriam.BackgroundJobs.Common.Exceptions;
using Eduriam.BackgroundJobs.Features.Leagues;
using Eduriam.BackgroundJobs.Features.Streak;
using Npgsql;

namespace Eduriam.BackgroundJobs;

public class Function : IHttpFunction
{
    private static readonly BackgroundJobsConfiguration Settings = BackgroundJobsConfiguration.Load();
    private readonly TournamentJobDispatcher _jobDispatcher = new(
        new TournamentJobHandler(Settings.TournamentSlots, Settings.TournamentSchedule.TimeZone, Settings.InternalApi));

    public async Task HandleAsync(HttpContext context)
    {
        if (!TryParseJobFromPath(context.Request.Path, out var job))
        {
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await context.Response.WriteAsync("Not found.", context.RequestAborted);
            return;
        }

        if (!HttpMethods.IsPost(context.Request.Method))
        {
            context.Response.StatusCode = StatusCodes.Status405MethodNotAllowed;
            await context.Response.WriteAsync("Only POST is supported.", context.RequestAborted);
            return;
        }

        try
        {
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__eduriamdb");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsync("Missing ConnectionStrings__eduriamdb.", context.RequestAborted);
                return;
            }

            await using var connection = new NpgsqlConnection(connectionString);
            await connection.OpenAsync(context.RequestAborted);

            if (string.Equals(job, Constants.StreaksJobsPathSegment, StringComparison.OrdinalIgnoreCase))
            {
                await StreaksJobHandler.RunAsync(connection, context.RequestAborted);
            }
            else
            {
                var utcNow = DateTime.UtcNow;
                await _jobDispatcher.DispatchAsync(job!, connection, utcNow, context.RequestAborted);
            }

            context.Response.StatusCode = StatusCodes.Status204NoContent;
        }
        catch (UnknownJobException exception)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await context.Response.WriteAsync(exception.Message, context.RequestAborted);
        }
        catch (Exception exception)
        {
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsync(exception.Message, context.RequestAborted);
        }
    }

    private static bool TryParseJobFromPath(PathString requestPath, out string? job)
    {
        job = null;
        var parts = requestPath.Value?.Split('/', StringSplitOptions.RemoveEmptyEntries);
        if (parts is null || parts.Length != 4)
            return false;

        if (!string.Equals(parts[0], "api", StringComparison.OrdinalIgnoreCase)
            || !string.Equals(parts[1], "jobs", StringComparison.OrdinalIgnoreCase)
            || !string.Equals(parts[3], "run", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(parts[2]))
            return false;

        job = parts[2];
        return true;
    }
}
