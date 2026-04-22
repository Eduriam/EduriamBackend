
namespace Eduriam.BackgroundJobs.Common;

internal sealed class BackgroundJobRunState
{
    public required string JobName { get; init; }
    public string? TraceParent { get; init; }
    public string? TraceState { get; init; }
    public string? GoogleCloudTraceContext { get; init; }
    public required string CorrelationId { get; init; }
}

internal static class BackgroundJobRun
{
    private static readonly AsyncLocal<BackgroundJobRunState?> CurrentRun = new();

    public static BackgroundJobRunState? Current => CurrentRun.Value;

    public static IDisposable Bind(BackgroundJobRunState state)
    {
        CurrentRun.Value = state;
        return new UnbindScope();
    }

    public static void ApplyOutboundHeadersTo(HttpRequestMessage request)
    {
        var run = CurrentRun.Value;
        if (run is null)
            return;

        if (!string.IsNullOrEmpty(run.TraceParent))
            request.Headers.TryAddWithoutValidation("traceparent", run.TraceParent);
        if (!string.IsNullOrEmpty(run.TraceState))
            request.Headers.TryAddWithoutValidation("tracestate", run.TraceState);
        if (!string.IsNullOrEmpty(run.GoogleCloudTraceContext))
            request.Headers.TryAddWithoutValidation("X-Cloud-Trace-Context", run.GoogleCloudTraceContext);
        if (!string.IsNullOrEmpty(run.CorrelationId))
            request.Headers.TryAddWithoutValidation("X-Correlation-Id", run.CorrelationId);
    }

    private sealed class UnbindScope : IDisposable
    {
        public void Dispose() => CurrentRun.Value = null;
    }
}
