using Microsoft.Extensions.DependencyInjection;

namespace AspNet.Extensions;

public static class ApiServiceCollectionExtensions
{
    public static IServiceCollection AddDefaultApiServices(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddHealthChecks();
        services.AddVersioningApis();

        return services;
    }
}
