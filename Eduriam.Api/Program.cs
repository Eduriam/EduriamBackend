using Eduriam.Api.Conventions;
using Eduriam.Api.Extensions;
using Eduriam.Data.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddControllers(options =>
{
    options.Conventions.Add(new KebabCaseControllerModelConvention());
});

builder.Services.AddServices(builder.Configuration);

Eduriam.Api.Extensions.ServiceCollectionExtensions.SetupConfiguration(builder.Configuration);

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
});

app.UseCors(Eduriam.Api.Extensions.ServiceCollectionExtensions.CorsPolicyName);

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

await dbContext.Database.MigrateAsync();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
