using System.Text;
using Eduriam.Api.Identity;
using Eduriam.Application.Config;
using Eduriam.Application.Extensions;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Extensions;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
            .AddCustomCors(configuration);

    private static IServiceCollection AddDatabase(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddDbContext<DataContext>(o => o.UseSqlServer(configuration.GetConnectionString("Default")));

    private static IServiceCollection AddIdentityServices(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddIdentity<User, IdentityRole>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.User.RequireUniqueEmail = true;
            options.Password.RequireDigit = true;
            options.Password.RequiredLength = 12;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
        })
        .AddEntityFrameworkStores<DataContext>()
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
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidAudience = configuration["SecuritySettings:Audience"],
                ValidIssuer = configuration["SecuritySettings:Issuer"],
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(configuration["SecuritySettings:Key"])
                )
            };
        });

        return serviceCollection;
    }

    private static IServiceCollection AddConfiguration(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        serviceCollection.Configure<EmailSettings>(configuration.GetSection("EmailSettings"));
        serviceCollection.Configure<LearningSettings>(configuration.GetSection("LearningSettings"));
        serviceCollection.Configure<SecuritySettings>(configuration.GetSection("SecuritySettings"));
        serviceCollection.Configure<SubscriptionSettings>(configuration.GetSection("SubscriptionSettings"));

        return serviceCollection;
    }

    private static IServiceCollection AddMapping(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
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
    {
        serviceCollection.AddCors(options =>
        {
            options.AddPolicy(CorsPolicyName,
                x =>
                {
                    x.WithOrigins(configuration["FrontendUrl"]!);
                });
        });
        return serviceCollection;
    }

    private static IServiceCollection AddRoleGuard(this IServiceCollection serviceCollection)
        => serviceCollection.AddScoped<IRoleGuard, RoleGuard>();

}
