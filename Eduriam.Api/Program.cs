using Eduriam.Api.Conventions;
using Eduriam.Api.Extensions;
using Microsoft.ApplicationInsights.AspNetCore.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseControllerModelConvention());
});

builder.Services.AddServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

if (builder.Environment.IsProduction())
{
    builder.Services.AddApplicationInsightsTelemetry(new ApplicationInsightsServiceOptions
    {
        ConnectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]
    });
}

var app = builder.Build();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Eduriam API");
    c.SwaggerEndpoint("/swagger/cms/swagger.json", "Eduriam CMS API");
});

if (app.Environment.IsProduction())
{
    //app.UseHttpsRedirection();
    app.UseCors(Eduriam.Api.Extensions.ServiceCollectionExtensions.CorsPolicyName);
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
