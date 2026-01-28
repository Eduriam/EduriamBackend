using System.Text;
using Eduriam.Api.Identity;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Extensions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Extensions;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace Eduriam.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public const string CorsPolicyName = "_allowEduriamFrontendOrigins";

    public static IServiceCollection AddServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddApiServices(configuration)
            .AddApplicationServices()
            .AddDataServices();

    private static IServiceCollection AddApiServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddDatabase(configuration)
            .AddIdentityServices()
            .AddAuthenticationServices(configuration)
            .AddConfiguration(configuration)
            .AddMapping()
            .AddSwagger()
            .AddRoleGuard()
            .AddCustomCors(configuration)
            .AddExternalServices()
            .AddExceptionHandlers();

    private static IServiceCollection AddDatabase(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddDbContext<AppDbContenxt>(o => o.UseSqlServer(configuration.GetConnectionString("Default")));

    private static IServiceCollection AddIdentityServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddIdentity<User, Role>(options =>
        {
            options.SignIn.RequireConfirmedAccount = true;
            options.User.RequireUniqueEmail = true;
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 12;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
        })
        .AddEntityFrameworkStores<AppDbContenxt>()
        .AddDefaultTokenProviders();

        return serviceCollection;
    }

    private static IServiceCollection AddAuthenticationServices(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.Configure<DataProtectionTokenProviderOptions>(opts => opts.TokenLifespan = TimeSpan.FromHours(10));

        serviceCollection.AddAuthentication(cfg =>
        {
            cfg.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            cfg.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(options =>
        {
            var securitySection = configuration.GetSection(SecurityOptions.SectionName);
            var securityOptions = securitySection.Get<SecurityOptions>()!;
            
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidAudience = securityOptions.Audience,
                ValidIssuer = securityOptions.Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(securityOptions.Key)
                )
            };
        });

        return serviceCollection;
    }

    private static IServiceCollection AddConfiguration(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName))
            .Configure<LearningOptions>(configuration.GetSection(LearningOptions.SectionName))
            .Configure<SecurityOptions>(configuration.GetSection(SecurityOptions.SectionName))
            .Configure<SubscriptionOptions>(configuration.GetSection(SubscriptionOptions.SectionName))
            .Configure<SwaggerOptions>(configuration.GetSection(SwaggerOptions.SectionName))
            .Configure<FrontendOptions>(configuration.GetSection(FrontendOptions.SectionName));

    private static IServiceCollection AddMapping(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
        serviceCollection.AddSingleton<UserMapper>();
        return serviceCollection;
    }

    private static IServiceCollection AddSwagger(this IServiceCollection serviceCollection)
        => serviceCollection.AddSwaggerGen(option =>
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
               option.AddSecurityRequirement(new OpenApiSecurityRequirement()
               {
                   {
                       new OpenApiSecurityScheme
                       {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                       },
                       Array.Empty<string>()
                   }
               });
           });

    private static IServiceCollection AddCustomCors(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddCors(options =>
            {
                var frontendSection = configuration.GetSection(FrontendOptions.SectionName);
                var frontendOptions = frontendSection.Get<FrontendOptions>()!;

                options.AddPolicy(CorsPolicyName,
                    x =>
                    {
                        x.WithOrigins(frontendOptions.BaseUrl);
                    });
            });

    private static IServiceCollection AddRoleGuard(this IServiceCollection serviceCollection)
        => serviceCollection.AddScoped<IRoleGuard, RoleGuard>();

    private static IServiceCollection AddExternalServices(this IServiceCollection serviceCollection)
        => serviceCollection.AddProblemDetails(options =>
            {
                options.CustomizeProblemDetails = context =>
                {
                    context.ProblemDetails.Instance = $"{context.HttpContext.Request.Method} {context.HttpContext.Request.Path}";

                    context.ProblemDetails.Extensions.TryAdd("requestId", context.HttpContext.TraceIdentifier);

                    var activity = context.HttpContext.Features.Get<IHttpActivityFeature>()?.Activity;
                    context.ProblemDetails.Extensions.TryAdd("traceId", activity?.Id);
                };
            });

    private static IServiceCollection AddExceptionHandlers(this IServiceCollection serviceCollection)
        => serviceCollection.AddExceptionHandler<CustomExceptionHandler>();
}
