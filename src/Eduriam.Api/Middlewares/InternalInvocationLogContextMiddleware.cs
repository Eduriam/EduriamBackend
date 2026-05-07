using System.Diagnostics;
using Serilog.Context;

namespace Eduriam.Api.Middlewares;

internal sealed class InternalInvocationLogContextMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        var disposables = new List<IDisposable>(capacity: 8);

        disposables.Add(LogContext.PushProperty("RequestId", context.TraceIdentifier));

        var activity = Activity.Current;
        if (activity is not null)
        {
            if (activity.TraceId != default)
                disposables.Add(LogContext.PushProperty("TraceId", activity.TraceId.ToHexString()));

            if (activity.SpanId != default)
                disposables.Add(LogContext.PushProperty("SpanId", activity.SpanId.ToHexString()));
        }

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
