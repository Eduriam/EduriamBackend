using Eduriam.Data.Unit;
using Microsoft.Extensions.DependencyInjection;

namespace Eduriam.Data.Extensions;
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddDataServices(this IServiceCollection serviceCollection)
        => serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();
}
