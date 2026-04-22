using System;
using Eduriam.BackgroundJobs.Logging;
using Google.Cloud.Functions.Hosting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Serilog;

namespace Eduriam.BackgroundJobs;

internal sealed class BackgroundJobsSerilogStartup : FunctionsStartup
{
    public override void ConfigureLogging(WebHostBuilderContext context, ILoggingBuilder logging)
    {
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(context.Configuration)
            .Enrich.FromLogContext()
            .Enrich.WithProperty("Service", "Eduriam.BackgroundJobs")
            .Enrich.With(new GoogleCloudTraceLogEventEnricher(() =>
                context.Configuration["GoogleCloud:ProjectId"]
                ?? Environment.GetEnvironmentVariable("GOOGLE_CLOUD_PROJECT")))
            .CreateLogger();

        logging.ClearProviders();
        logging.AddSerilog(Log.Logger, dispose: false);
    }

    public override void ConfigureServices(WebHostBuilderContext context, IServiceCollection services) =>
        services.AddHttpClient();
}
