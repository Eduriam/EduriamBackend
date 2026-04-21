using Google.Cloud.Diagnostics.AspNetCore3;
using Google.Cloud.Diagnostics.Common;

namespace Eduriam.Api.Hosting;

internal static class GoogleCloudDiagnosticsExtensions
{
    internal static bool RunsOnGoogleCloud() =>
        !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("K_SERVICE"))
        || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GOOGLE_CLOUD_RUN_SERVICE"))
        || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("FUNCTION_TARGET"))
        || !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("GAE_SERVICE"));

    internal static IHostApplicationBuilder AddEduriamGoogleDiagnostics(this IHostApplicationBuilder builder)
    {
        if (!RunsOnGoogleCloud())
            return builder;

        var traceOptions = TraceOptions.Create(bufferOptions: BufferOptions.NoBuffer());

        builder.Services.AddGoogleTraceForAspNetCore(new AspNetCoreTraceOptions
        {
            ServiceOptions = new TraceServiceOptions
            {
                Options = traceOptions
            }
        });

        builder.Services.AddGoogleErrorReportingForAspNetCore(new ErrorReportingServiceOptions());

        return builder;
    }
}
