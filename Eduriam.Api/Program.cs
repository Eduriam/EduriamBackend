using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Eduriam.Api.DependencyInjection;
using Eduriam.Api.Middleware;
using Eduriam.Data.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connection = builder.Configuration.GetConnectionString("Default");

builder.Services.AddDbContext<DataContext>(o => o.UseSqlServer(connection, o => o.EnableRetryOnFailure()));

builder.Services.AddCustomServices(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(option =>
{
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var MyAllowFrontendOrigins = "_myAllowFrontendOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(MyAllowFrontendOrigins,
                      x =>
                      {
                          x.WithOrigins(builder.Configuration["FrontendUrl"]!);
                      });
});

if (builder.Environment.IsProduction())
{
    builder.Services.AddApplicationInsightsTelemetry(new Microsoft.ApplicationInsights.AspNetCore.Extensions.ApplicationInsightsServiceOptions
    {
        ConnectionString = builder.Configuration["APPLICATIONINSIGHTS_CONNECTION_STRING"]
    });
}

var app = builder.Build();
app.UseMiddleware<ErrorHandlingMiddleware>();


//using (var serviceScope = app.Services.GetService<IServiceScopeFactory>().CreateScope())
//{
//    var context = serviceScope.ServiceProvider.GetRequiredService<DataContext>();
//    context.Database.Migrate();
//}

app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsProduction())
{
    //app.UseHttpsRedirection();
    app.UseCors(MyAllowFrontendOrigins);
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.RunAsync();
