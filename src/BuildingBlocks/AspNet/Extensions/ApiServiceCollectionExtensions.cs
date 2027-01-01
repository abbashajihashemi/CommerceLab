using BuildingBlocks.AspNet.ExceptionHandlers;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.AspNet.Extensions;

public static class ApiServiceCollectionExtensions
{
    public static IServiceCollection AddDefaultApiServices(this IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddHealthChecks();
        services.AddVersioningApis();

        services.AddProblemDetails();

        services.AddExceptionHandler<ValidationExceptionHandler>();
        services.AddExceptionHandler<NotFoundExceptionHandler>();
        services.AddExceptionHandler<InfrastructureExceptionHandler>();
        services.AddExceptionHandler<GlobalExceptionHandler>();

        return services;
    }
}