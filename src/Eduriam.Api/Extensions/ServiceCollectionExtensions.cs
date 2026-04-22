using System.Text;
using System.Text.Json;
using Eduriam.Api.Filters;
using Eduriam.Api.Identity;
using Eduriam.Api.Middlewares;
using Eduriam.Application.Extensions;
using Eduriam.Application.Mappers;
using Eduriam.Application.Models.Courses.Catalog;
using Eduriam.Application.Models.Notices;
using Eduriam.Application.Options;
using Eduriam.Data.Data;
using Eduriam.Data.Entities;
using Eduriam.Data.Enums;
using Eduriam.Data.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace Eduriam.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public const string CorsPolicyName = "_allowEduriamFrontendOrigins";
    public const string ApiAuthScheme = "ApiBearer";
    public const string CmsApiAuthScheme = "CmsBearer";
    public const string InternalApiAuthScheme = "InternalBearer";
    private const string DatabaseName = "eduriamdb";
    private const string AppSchema = "eduriam";
    private const string MigrationsHistoryTableName = "__EFMigrationsHistory";

    public static IServiceCollection AddServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddApiServices(configuration)
            .AddApplicationServices();

    private static IServiceCollection AddApiServices(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddDatabase(configuration)
            .AddCustomDistributedCaching(configuration)
            .AddIdentityServices()
            .AddAuthenticationServices(configuration)
            .AddConfiguration(configuration)
            .AddMapping()
            .AddSwagger()
            .AddHttpContextAccessor()
            .AddCurrentUserContext()
            .AddCustomCors(configuration)
            .AddExternalServices()
            .AddExceptionHandlers()
            .AddFluentValidationMvc();

    private static IServiceCollection AddFluentValidationMvc(this IServiceCollection serviceCollection)
    {
        serviceCollection.AddScoped<FluentValidationActionFilter>();
        serviceCollection.Configure<MvcOptions>(options =>
            options.Filters.AddService<FluentValidationActionFilter>());
        return serviceCollection;
    }

    private static IServiceCollection AddDatabase(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddDbContext<AppDbContext>(o =>
            o.UseNpgsql(configuration.GetConnectionString(name: DatabaseName),
                npgsql => npgsql.MigrationsHistoryTable(MigrationsHistoryTableName, AppSchema)));

    private static IServiceCollection AddIdentityServices(this IServiceCollection serviceCollection)
    {
        const string emailConfirmationProvider = "EmailConfirmation";

        serviceCollection.AddIdentity<User, Role>(options =>
        {
            options.Tokens.EmailConfirmationTokenProvider = emailConfirmationProvider;

            options.SignIn.RequireConfirmedEmail = true;

            options.User.RequireUniqueEmail = true;
            options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

            options.Password.RequiredLength = 12;
            options.Password.RequireNonAlphanumeric = true;
            options.Password.RequireUppercase = true;
            options.Password.RequireLowercase = true;
            options.Password.RequireDigit = true;
        })
        .AddEntityFrameworkStores<AppDbContext>()
        .AddDefaultTokenProviders()
        .AddTokenProvider<DataProtectorTokenProvider<User>>(emailConfirmationProvider);

        // Password reset, change email, etc. use the default data-protection provider (short-lived).
        serviceCollection.Configure<DataProtectionTokenProviderOptions>(TokenOptions.DefaultProvider,
            opts => opts.TokenLifespan = TimeSpan.FromHours(10));

        serviceCollection.Configure<DataProtectionTokenProviderOptions>(emailConfirmationProvider, opts =>
        {
            opts.Name = emailConfirmationProvider;
            opts.TokenLifespan = TimeSpan.FromDays(90);
        });

        return serviceCollection;
    }

    private static IServiceCollection AddAuthenticationServices(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()!;
        var cmsApiOptions = configuration.GetSection(CmsJwtOptions.SectionName).Get<CmsJwtOptions>()!;
        var internalApiJwtOptions = configuration.GetSection(InternalJwtOptions.SectionName).Get<InternalJwtOptions>()!;

        serviceCollection.AddAuthentication(cfg =>
        {
            cfg.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            cfg.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        })
        .AddJwtBearer(ApiAuthScheme, options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidAudience = jwtOptions.Audience,
                ValidIssuer = jwtOptions.Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtOptions.Key)
                )
            };
        })
        .AddJwtBearer(CmsApiAuthScheme, options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidAudience = cmsApiOptions.Audience,
                ValidIssuer = cmsApiOptions.Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(cmsApiOptions.Key)
                )
            };
        })
        .AddJwtBearer(InternalApiAuthScheme, options =>
        {
            options.TokenValidationParameters = new TokenValidationParameters()
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidAudience = internalApiJwtOptions.Audience,
                ValidIssuer = internalApiJwtOptions.Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(internalApiJwtOptions.Key)
                )
            };
        });

        return serviceCollection;
    }

    private static IServiceCollection AddConfiguration(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.Configure<EmailOptions>(configuration.GetSection(EmailOptions.SectionName))
            .Configure<LearningOptions>(configuration.GetSection(LearningOptions.SectionName))
            .Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName))
            .Configure<SubscriptionOptions>(configuration.GetSection(SubscriptionOptions.SectionName))
            .Configure<NoticeOptions>(configuration.GetSection(NoticeOptions.SectionName))
            .Configure<SwaggerOptions>(configuration.GetSection(SwaggerOptions.SectionName))
            .Configure<FrontendOptions>(configuration.GetSection(FrontendOptions.SectionName))
            .Configure<CmsJwtOptions>(configuration.GetSection(CmsJwtOptions.SectionName))
            .Configure<InternalJwtOptions>(configuration.GetSection(InternalJwtOptions.SectionName))
            .Configure<GoogleAuthOptions>(configuration.GetSection(GoogleAuthOptions.SectionName));

    private static IServiceCollection AddMapping(this IServiceCollection serviceCollection)
    {
        return serviceCollection.AddSingleton<UserMapper>()
            .AddSingleton<CourseMapper>()
            .AddSingleton<LessonMapper>()
            .AddSingleton<AtomMapper>()
            .AddSingleton<ExerciseMapper>()
            .AddSingleton<StudyMapper>()
            .AddSingleton<SectionMapper>()
            .AddSingleton<ChapterMapper>()
            .AddSingleton<CertificateMapper>()
            .AddSingleton<ShopMapper>()
            .AddSingleton<AchievementMapper>()
            .AddSingleton<NoticeMapper>();
    }

    private static IServiceCollection AddSwagger(this IServiceCollection serviceCollection)
        => serviceCollection.AddSwaggerGen(options =>
           {
               options.SwaggerDoc("v1", new OpenApiInfo { Title = "Eduriam API", Version = "v1" });
               options.SwaggerDoc("cms", new OpenApiInfo { Title = "Eduriam CMS API", Version = "v1" });
               options.SwaggerDoc("internal", new OpenApiInfo { Title = "Eduriam Internal API", Version = "v1" });

               options.SupportNonNullableReferenceTypes();
               options.NonNullableReferenceTypesAsRequired();
               options.UseAllOfToExtendReferenceSchemas();
               options.UseOneOfForPolymorphism();
               options.SelectSubTypesUsing(type =>
               {
                   if (type == typeof(ProductBaseModel))
                       return [typeof(ProductCourseModel), typeof(ProductLearningPathModel)];
                   if (type == typeof(NoticeModel))
                   {
                       return
                       [
                           typeof(StreakMilestoneNoticeModel),
                           typeof(StreakLostNoticeModel),
                           typeof(StreakSavedNoticeModel),
                           typeof(LeaguePromotedNoticeModel),
                           typeof(LeagueDemotedNoticeModel),
                           typeof(AchievementEarnedNoticeModel),
                           typeof(ChestRewardNoticeModel),
                           typeof(FreeTrialNoticeModel),
                           typeof(FreeTrialEndNoticeModel),
                           typeof(CourseCompletedNoticeModel)
                       ];
                   }

                   return [];
               });
               options.SelectDiscriminatorNameUsing(type =>
                   type == typeof(ProductBaseModel) || type == typeof(NoticeModel)
                       ? "type"
                       : null);
               options.SelectDiscriminatorValueUsing(type =>
               {
                   if (type == typeof(ProductCourseModel))
                       return ((int)ProductType.Course).ToString();
                   if (type == typeof(ProductLearningPathModel))
                       return ((int)ProductType.StudyPath).ToString();
                   if (type == typeof(StreakMilestoneNoticeModel))
                       return ((int)NoticeType.STREAK_MILESTONE).ToString();
                   if (type == typeof(StreakLostNoticeModel))
                       return ((int)NoticeType.STREAK_LOST).ToString();
                   if (type == typeof(StreakSavedNoticeModel))
                       return ((int)NoticeType.STREAK_SAVED).ToString();
                   if (type == typeof(LeaguePromotedNoticeModel))
                       return ((int)NoticeType.LEAGUE_PROMOTED).ToString();
                   if (type == typeof(LeagueDemotedNoticeModel))
                       return ((int)NoticeType.LEAGUE_DEMOTED).ToString();
                   if (type == typeof(AchievementEarnedNoticeModel))
                       return ((int)NoticeType.ACHIEVEMENT_EARNED).ToString();
                   if (type == typeof(ChestRewardNoticeModel))
                       return ((int)NoticeType.CHEST_REWARD).ToString();
                   if (type == typeof(FreeTrialNoticeModel))
                       return ((int)NoticeType.FREE_TRIAL).ToString();
                   if (type == typeof(FreeTrialEndNoticeModel))
                       return ((int)NoticeType.FREE_TRIAL_END).ToString();
                   if (type == typeof(CourseCompletedNoticeModel))
                       return ((int)NoticeType.COURSE_COMPLETED).ToString();

                   return null;
               });

               options.SchemaFilter<ProblemDetailsSchemaFilter>();
               options.SchemaFilter<EnumVarNamesSchemaFilter>();
               options.SchemaFilter<OptionalSchemaFilter>();
               options.SchemaFilter<OptionalPatchPropertiesSchemaFilter>();

               options.DocInclusionPredicate((docName, apiDesc) =>
               {
                   var groupName = apiDesc.GroupName ?? "v1";
                   return groupName == docName;
               });

               options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, new OpenApiSecurityScheme
               {
                   Name = "JWT Authentication",
                   Description = "Enter your JWT token",
                   In = ParameterLocation.Header,
                   Type = SecuritySchemeType.Http,
                   Scheme = JwtBearerDefaults.AuthenticationScheme,
                   BearerFormat = "JWT",
               });
               options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
               {
                   [new OpenApiSecuritySchemeReference(JwtBearerDefaults.AuthenticationScheme, document)] = []
               });
           });

    private static IServiceCollection AddCustomCors(this IServiceCollection serviceCollection, IConfiguration configuration)
        => serviceCollection.AddCors(options =>
            {
                var frontendSection = configuration.GetSection(FrontendOptions.SectionName);
                var frontendOptions = frontendSection.Get<FrontendOptions>()!;

                options.AddPolicy(CorsPolicyName, x =>
                {
                    x.WithOrigins(frontendOptions.BaseUrl)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
            });

    private static IServiceCollection AddCurrentUserContext(this IServiceCollection serviceCollection)
        => serviceCollection.AddScoped<ICurrentUserContext, CurrentUserContext>();

    private static IServiceCollection AddExternalServices(this IServiceCollection serviceCollection)
        => serviceCollection.AddHttpClient("GoogleAuth").Services
            .AddProblemDetails(options =>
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
        => serviceCollection.AddExceptionHandler<GlobalExceptionHandler>();

    public static void SetupConfiguration(IConfiguration configuration)
    {
        var appSecretsJson = Environment.GetEnvironmentVariable("AppSecretsJson");
        if (!string.IsNullOrEmpty(appSecretsJson))
        {
            var settings = JsonSerializer.Deserialize<AppSecretsSettings>(appSecretsJson);
            if (settings is not null)
            {
                configuration["GoogleAuth:ClientId"] = settings.GoogleAuth.ClientId;
                configuration["GoogleAuth:ClientSecret"] = settings.GoogleAuth.ClientSecret;
                configuration["GoogleAuth:RedirectUri"] = settings.GoogleAuth.RedirectUri;
                configuration["CmsApiJwt:Key"] = settings.Auth.CmsApiJwtKey;
                configuration["InternalApiJwt:Key"] = settings.Auth.InternalApiJwtKey;
                configuration["ApiJwt:Key"] = settings.Auth.ApiJwtKey;
                configuration["EmailSettings:ApiKey"] = settings.Auth.MailingApiKeys;
            }
        }

        ApplyLegacyGoogleAuthOverride(configuration);
    }

    private static void ApplyLegacyGoogleAuthOverride(IConfiguration configuration)
    {
        var googleAuthJson = Environment.GetEnvironmentVariable("GoogleAuthJson");
        if (string.IsNullOrEmpty(googleAuthJson))
            return;

        var settings = JsonSerializer.Deserialize<GoogleAuthSettings>(googleAuthJson);
        if (settings is null)
            return;

        configuration["GoogleAuth:ClientId"] = settings.ClientId;
        configuration["GoogleAuth:ClientSecret"] = settings.ClientSecret;
        configuration["GoogleAuth:RedirectUri"] = settings.RedirectUri;
    }

    private sealed class AppSecretsSettings
    {
        public GoogleAuthSettings GoogleAuth { get; set; } = new();
        public AppAuthSecretsSettings Auth { get; set; } = new();
    }

    private sealed class GoogleAuthSettings
    {
        public string ClientId { get; set; } = default!;
        public string ClientSecret { get; set; } = default!;
        public string RedirectUri { get; set; } = default!;
    }

    private sealed class AppAuthSecretsSettings
    {
        public string CmsApiJwtKey { get; set; } = default!;
        public string InternalApiJwtKey { get; set; } = default!;
        public string ApiJwtKey { get; set; } = default!;
        public string MailingApiKeys { get; set; } = default!;
    }

    private static IServiceCollection AddCustomDistributedCaching(this IServiceCollection serviceCollection,
        IConfiguration configuration)
    {
        const string name = "PostgresCache";

        serviceCollection.AddDistributedPostgresCache(options =>
        {
            options.ConnectionString = configuration.GetConnectionString(DatabaseName);
            configuration.GetSection(name).Bind(options);
        });


        return serviceCollection;
    }
}
