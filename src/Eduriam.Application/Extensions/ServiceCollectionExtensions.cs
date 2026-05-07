using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Eduriam.Application.Time;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace Eduriam.Application.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        => services.AddScoped<IAuthService, AuthService>()
            .AddScoped<IUsernameGeneratorService, UsernameGeneratorService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<IDeviceTokenService, DeviceTokenService>()
            .AddScoped<IUserChestService, UserChestService>()
            .AddScoped<ICertificateService, CertificateService>()
            .AddScoped<ICourseService, CourseService>()
            .AddScoped<ICourseProgressComputation, ProductProgressComputation>()
            .AddScoped<IProductService, ProductService>()
            .AddScoped<IStudyPathService, StudyPathService>()
            .AddScoped<IChapterService, ChapterService>()
            .AddScoped<ISectionService, SectionService>()
            .AddScoped<ILessonService, LessonService>()
            .AddScoped<IAtomService, AtomsService>()
            .AddScoped<IStudyBlockService, StudyBlockService>()
            .AddScoped<IStudySessionService, StudySessionService>()
            .AddScoped<IStudyPlanService, StudyPlanService>()
            .AddScoped<ISubscriptionService, SubscriptionService>()
            .AddScoped<IStripeSubscriptionWebhookService, StripeSubscriptionWebhookService>()
            .AddScoped<IReportService, ReportService>()
            .AddScoped<IShopService, ShopService>()
            .AddScoped<IAchievementService, AchievementService>()
            .AddScoped<IAchievementProgressService, AchievementProgressService>()
            .AddScoped<ILeagueProgressService, LeagueProgressService>()
            .AddScoped<ILeagueLeaderboardService, LeagueLeaderboardService>()
            .AddScoped<IFeedNoticePublisher, FeedNoticePublisherService>()
            .AddScoped<IFeedService, FeedService>()
            .AddScoped<INoticeService, NoticeService>()
            .AddScoped<IUtcClock, SystemUtcClock>()
            .AddScoped<IStreakService, StreakService>()
            .AddScoped<IJwtService, JwtService>()
            .AddScoped<ITokenService, TokenService>()
            .AddScoped<IEmailService, EmailService>()
            .AddScoped<IUserDefaultShopItemsService, UserDefaultShopItemsService>()
            .AddScoped<IExternalClientsAuthService, ExternalClientsAuthService>()
            .AddScoped<ICmsAuthService, CmsAuthService>()
            .AddScoped<IInternalAuthService, InternalAuthService>()
            .AddScoped<IGoogleAuthService, GoogleAuthService>()
            .AddScoped<ITournamentSettlementService, TournamentSettlementService>()
            .AddScoped<IPushNotificationService, PushNotificationService>()
            .AddValidatorsFromAssembly();

    private static IServiceCollection AddValidatorsFromAssembly(this IServiceCollection services)
    {
        var assembly = typeof(ServiceCollectionExtensions).Assembly;
        var validatorTypes = assembly.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.GetInterfaces()
                .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>)));
        foreach (var validatorType in validatorTypes)
        {
            var interfaceType = validatorType.GetInterfaces()
                .First(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IValidator<>));
            services.AddScoped(interfaceType, validatorType);
        }
        return services;
    }
}
