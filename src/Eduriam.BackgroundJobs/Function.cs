using Eduriam.BackgroundJobs.Common;
using Eduriam.BackgroundJobs.Common.Exceptions;
using Eduriam.BackgroundJobs.Features.Leagues;
using Eduriam.BackgroundJobs.Features.Streak;
using Eduriam.BackgroundJobs.Features.StudyReminders;
using Google.Cloud.Functions.Framework;
using Google.Cloud.Functions.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Npgsql;

namespace Eduriam.BackgroundJobs;

[FunctionsStartup(typeof(BackgroundJobsSerilogStartup))]
public class Function : IHttpFunction
{
    private const string ConnectionStringEnvironmentVariable = "ConnectionStrings__eduriamdb";
    private readonly ILogger<Function> _logger;
    private readonly JobDispatcher _jobDispatcher;

    public Function(ILogger<Function> logger, ILoggerFactory loggerFactory, IHttpClientFactory httpClientFactory)
    {
        var appSecrets = AppSecrets.Load();
        var settings = BackgroundJobsConfiguration.Load(appSecrets);
        _logger = logger;
        var pushSender = new FirebasePushSender(settings.StudyReminders.FirebaseServiceAccountJson, settings.StudyReminders.FirebaseAppName);
        _jobDispatcher = new(
            new TournamentJobHandler(
                settings.TournamentSlots,
                settings.TournamentSchedule.TimeZone,
                settings.TournamentSchedule.ActiveWeekDurationHours,
                settings.TournamentSchedule.LeaderboardRiskNotificationOffsetHours,
                settings.TournamentSchedule.LeaderboardRiskNotificationWindowHours,
                settings.InternalApi,
                pushSender,
                httpClientFactory,
                loggerFactory.CreateLogger<TournamentJobHandler>()),
            new StreaksJobHandler(
                loggerFactory.CreateLogger<StreaksJobHandler>(),
                pushSender),
            new StudyRemindersJobHandler(
                settings.StudyReminders,
                loggerFactory.CreateLogger<StudyRemindersJobHandler>()),
            loggerFactory.CreateLogger<JobDispatcher>());
    }

    public async Task HandleAsync(HttpContext context)
    {
        if (HttpMethods.IsGet(context.Request.Method) && context.Request.Path == "/health")
        {
            context.Response.StatusCode = StatusCodes.Status204NoContent;
            return;
        }

        var (isValidRequest, job) = await TryGetValidJobAsync(context);
        if (!isValidRequest)
            return;

        var runState = CreateRunState(context, job);
        using (BackgroundJobRun.Bind(runState))
        using (_logger.BeginScope(CreateLoggingScope(context, runState)))
        {
            try
            {
                _logger.LogInformation("Job {Job} invoked: {Method} {Path}", job, context.Request.Method, context.Request.Path);

                if (!TryGetConnectionString(out var connectionString))
                {
                    _logger.LogError("Missing {ConnectionStringKey} for job {Job}", ConnectionStringEnvironmentVariable, job);
                    await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, "Missing ConnectionStrings__eduriamdb.");
                    return;
                }

                await using var connection = new NpgsqlConnection(connectionString);
                await connection.OpenAsync(context.RequestAborted);
                await _jobDispatcher.DispatchAsync(job, connection, DateTime.UtcNow, context.RequestAborted);

                _logger.LogInformation("Job {Job} completed", job);
                context.Response.StatusCode = StatusCodes.Status204NoContent;
            }
            catch (UnknownJobException exception)
            {
                _logger.LogWarning(exception, "Unknown job {Job}", job);
                await WriteResponseAsync(context, StatusCodes.Status400BadRequest, exception.Message);
            }
            catch (Exception exception)
            {
                _logger.LogError(exception, "Job {Job} failed", job);
                await WriteResponseAsync(context, StatusCodes.Status500InternalServerError, exception.Message);
            }
        }
    }

    private static async Task<(bool IsValidRequest, string Job)> TryGetValidJobAsync(HttpContext context)
    {
        if (!TryParseJobFromPath(context.Request.Path, out var parsedJob))
        {
            await WriteResponseAsync(context, StatusCodes.Status404NotFound, "Not found.");
            return (false, string.Empty);
        }

        if (!HttpMethods.IsPost(context.Request.Method))
        {
            await WriteResponseAsync(context, StatusCodes.Status405MethodNotAllowed, "Only POST is supported.");
            return (false, string.Empty);
        }

        return (true, parsedJob!);
    }

    private static BackgroundJobRunState CreateRunState(HttpContext context, string job)
        => new()
        {
            JobName = job,
            CorrelationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault() ?? Guid.NewGuid().ToString("N"),
            TraceParent = context.Request.Headers["traceparent"].FirstOrDefault(),
            TraceState = context.Request.Headers["tracestate"].FirstOrDefault(),
            GoogleCloudTraceContext = context.Request.Headers["X-Cloud-Trace-Context"].FirstOrDefault()
        };

    private static Dictionary<string, object?> CreateLoggingScope(HttpContext context, BackgroundJobRunState runState)
        => new()
        {
            ["Job"] = runState.JobName,
            ["CorrelationId"] = runState.CorrelationId,
            ["TraceParent"] = runState.TraceParent ?? string.Empty,
            ["Path"] = context.Request.Path.Value ?? string.Empty
        };

    private static bool TryGetConnectionString(out string connectionString)
    {
        connectionString = Environment.GetEnvironmentVariable(ConnectionStringEnvironmentVariable) ?? string.Empty;
        return !string.IsNullOrWhiteSpace(connectionString);
    }

    private static async Task WriteResponseAsync(HttpContext context, int statusCode, string message)
    {
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(message, context.RequestAborted);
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
