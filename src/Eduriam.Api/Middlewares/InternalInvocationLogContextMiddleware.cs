using Serilog.Context;

namespace Eduriam.Api.Middlewares;

/// <summary>
/// Pushes background-job / scheduler correlation headers into Serilog <see cref="LogContext"/> for internal API routes.
/// </summary>
internal sealed class InternalInvocationLogContextMiddleware(RequestDelegate next)
{
    private static readonly PathString Prefix = "/api/internal";

    public async Task InvokeAsync(HttpContext context)
    {
        if (!context.Request.Path.StartsWithSegments(Prefix))
        {
            await next(context);
            return;
        }

        var disposables = new List<IDisposable>(capacity: 4);

        var correlationId = context.Request.Headers["X-Correlation-Id"].FirstOrDefault();
        if (!string.IsNullOrEmpty(correlationId))
            disposables.Add(LogContext.PushProperty("CorrelationId", correlationId));

        var traceParent = context.Request.Headers["traceparent"].FirstOrDefault();
        if (!string.IsNullOrEmpty(traceParent))
            disposables.Add(LogContext.PushProperty("TraceParent", traceParent));

        foreach (var header in context.Request.Headers)
        {
            if (header.Key.StartsWith("X-CloudScheduler", StringComparison.OrdinalIgnoreCase))
                disposables.Add(LogContext.PushProperty(header.Key, header.Value.ToString()));
        }

        try
        {
            await next(context);
        }
        finally
        {
            for (var i = disposables.Count - 1; i >= 0; i--)
                disposables[i].Dispose();
        }
    }
}
