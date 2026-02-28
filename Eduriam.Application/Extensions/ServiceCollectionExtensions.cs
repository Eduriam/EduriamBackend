using Eduriam.Application.Services;
using Eduriam.Application.Services.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace Eduriam.Application.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        => services.AddScoped<IUserAuthService, UserAuthService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<ICourseService, CourseService>()
            .AddScoped<IChapterService, ChapterService>()
            .AddScoped<ISectionService, SectionService>()
            .AddScoped<ILessonService, LessonService>()
            .AddScoped<IExerciseService, ExerciseService>()
            .AddScoped<ILessonItemService, LessonItemService>()
            .AddScoped<ILearningService, LearningService>()
            .AddScoped<ISubscriptionService, SubscriptionService>()
            .AddScoped<IJwtService, JwtService>()
            .AddScoped<IEmailService, EmailService>()
            .AddScoped<ICmsAuthService, CmsAuthService>();
}
