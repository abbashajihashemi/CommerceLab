using System.Reflection;
using BuildingBlocks.Application.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Application.DependencyInjection;

public static class ApplicationServicesRegistration
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        params Assembly[] handlerAssemblies)
    {
        services.AddScoped<IDispatcher, Dispatcher>();

        var handlerType = typeof(IHandler<,>);
        var types = handlerAssemblies
            .Distinct()
            .SelectMany(a => a.GetTypes())
            .Where(t => t is { IsClass: true, IsAbstract: false });

        foreach (var type in types)
        foreach (var i in type.GetInterfaces()
                     .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == handlerType))
            services.AddScoped(i, type);

        return services;
    }
}