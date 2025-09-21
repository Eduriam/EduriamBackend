using Eduriam.Application.Helpers;
using Eduriam.Application.Services;
using Eduriam.Application.Services.Auth;
using Eduriam.Application.Services.Contracts;
using Microsoft.Extensions.DependencyInjection;

namespace Eduriam.Application.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        => services.AddScoped<IUserAuthService, UserAuthService>()
            .AddScoped<IUserService, UserService>()
            .AddScoped<ICourseService, CourseService>()
            .AddScoped<ILessonService, LessonService>()
            .AddScoped<ILessonItemService, LessonItemService>()
            .AddScoped<IExerciseService, ExerciseService>()
            .AddScoped<ILearningService, LearningService>()
            .AddScoped<ISubscriptionService, SubscriptionService>()
            .AddScoped<IJwtService, JwtService>()
            .AddScoped<EmailService>();
}
