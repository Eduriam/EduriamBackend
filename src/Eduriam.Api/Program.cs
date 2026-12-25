using Eduriam.Api.Conventions;
using Eduriam.Api.Extensions;
using Eduriam.Api.Hosting;
using Eduriam.Api.Logging;
using Eduriam.Api.Middlewares;
using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.HttpOverrides;
using System.Net;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((HostBuilderContext hostContext, IServiceProvider _, LoggerConfiguration loggerConfiguration) =>
{
    loggerConfiguration
        .ReadFrom.Configuration(hostContext.Configuration)
        .Enrich.WithProperty("Application", hostContext.HostingEnvironment.ApplicationName)
        .Enrich.With(new GoogleCloudTraceLogEventEnricher(() =>
            hostContext.Configuration["GoogleCloud:ProjectId"]
            ?? Environment.GetEnvironmentVariable("GOOGLE_CLOUD_PROJECT")));
}, preserveStaticLogger: false, writeToProviders: false);

builder.AddEduriamGoogleDiagnostics();

builder.AddServiceDefaults();

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseControllerModelConvention());
})
.AddNewtonsoftJson(o =>
{
    o.SerializerSettings.Converters.Add(new Eduriam.Application.Models.Common.OptionalJsonConverterFactory());
    o.SerializerSettings.Converters.Add(new Eduriam.Application.Models.Common.JsonDocumentNewtonsoftJsonConverter());
});

Eduriam.Api.Extensions.ServiceCollectionExtensions.SetupConfiguration(builder.Configuration);

builder.Services.AddServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddScoped<Eduriam.Application.Services.Implementations.CmsCourseImportService>();

var app = builder.Build();

if (IPAddress.TryParse(builder.Configuration["Deployment:ProxyAddress"], out var proxy))
{
    var forwardedHeaders = new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
    };
    forwardedHeaders.KnownProxies.Add(proxy);
    app.UseForwardedHeaders(forwardedHeaders);
}

app.MapDefaultEndpoints();
if (!app.Environment.IsDevelopment())
{
    app.MapGet("/health", async (AppDbContext database, CancellationToken cancellationToken) =>
        await database.Database.CanConnectAsync(cancellationToken)
            ? Results.Ok()
            : Results.StatusCode(StatusCodes.Status503ServiceUnavailable));
}
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseMiddleware<InternalInvocationLogContextMiddleware>();

app.UseSerilogRequestLogging(options =>
{
    options.EnrichDiagnosticContext = (diagnosticContext, httpContext) =>
    {
        diagnosticContext.Set("RequestHost", httpContext.Request.Host.Value ?? string.Empty);
        diagnosticContext.Set("UserAgent", httpContext.Request.Headers.UserAgent.ToString());

        if (httpContext.Request.Path.StartsWithSegments("/internal-api"))
        {
            // These forwarded headers are captured for diagnostics/correlation only and must not be treated as trusted auth signals.
            var correlationId = httpContext.Request.Headers["X-Correlation-Id"].FirstOrDefault();
            if (!string.IsNullOrEmpty(correlationId))
                diagnosticContext.Set("CorrelationId", correlationId);

            var traceParent = httpContext.Request.Headers["traceparent"].FirstOrDefault();
            if (!string.IsNullOrEmpty(traceParent))
                diagnosticContext.Set("TraceParent", traceParent);

            foreach (var header in httpContext.Request.Headers)
            {
                if (header.Key.StartsWith("X-CloudScheduler", StringComparison.OrdinalIgnoreCase))
                    diagnosticContext.Set(header.Key.Replace('-', '_'), header.Value.ToString());
            }
        }
    };
});

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Eduriam API");
    c.SwaggerEndpoint("/swagger/cms/swagger.json", "Eduriam CMS API");
    c.SwaggerEndpoint("/swagger/internal/swagger.json", "Eduriam Internal API");
});

app.UseCors(Eduriam.Api.Extensions.ServiceCollectionExtensions.CorsPolicyName);

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

await dbContext.Database.MigrateAsync();
await DeploymentClientProvisioning.ApplyAsync(dbContext, app.Configuration);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
