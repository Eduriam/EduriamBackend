using Eduriam.Api.Conventions;
using Eduriam.Api.Extensions;
using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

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

ServiceCollectionExtensions.SetupConfiguration(builder.Configuration);

builder.Services.AddServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

app.MapDefaultEndpoints();
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Eduriam API");
    c.SwaggerEndpoint("/swagger/cms/swagger.json", "Eduriam CMS API");
    c.SwaggerEndpoint("/swagger/internal/swagger.json", "Eduriam Internal API");
});

app.UseCors(ServiceCollectionExtensions.CorsPolicyName);

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

await dbContext.Database.MigrateAsync();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
