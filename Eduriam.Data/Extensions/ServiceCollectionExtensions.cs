using Eduriam.Data.Repositories;
using Eduriam.Data.Repositories.Implementations;
using Microsoft.Extensions.DependencyInjection;

namespace Eduriam.Data.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataServices(this IServiceCollection serviceCollection)
        => serviceCollection.AddScoped<IUserRepository, UserRepository>()
            .AddScoped<ICourseRepository, CourseRepository>()
            .AddScoped<ILessonItemRepository, LessonItemRepository>()
            .AddScoped<ILessonRepository, LessonRepository>()
            .AddScoped<IExerciseRepository, ExerciseRepository>()
            .AddScoped<ICmsClientRepository, CmsClientRepository>();
}
