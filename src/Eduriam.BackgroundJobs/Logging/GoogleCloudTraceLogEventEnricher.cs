using System.Diagnostics;
using Serilog.Core;
using Serilog.Events;

namespace Eduriam.BackgroundJobs.Logging;

internal sealed class GoogleCloudTraceLogEventEnricher(Func<string?> resolveProjectId) : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var projectId = resolveProjectId();
        if (string.IsNullOrWhiteSpace(projectId))
            return;

        var activity = Activity.Current;
        if (activity is null || activity.TraceId == default)
            return;

        var traceHex = activity.TraceId.ToHexString();
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(
            "logging.googleapis.com/trace",
            $"projects/{projectId}/traces/{traceHex}"));

        if (activity.SpanId != default)
        {
            logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty(
                "logging.googleapis.com/spanId",
                activity.SpanId.ToHexString()));
        }
    }
}
