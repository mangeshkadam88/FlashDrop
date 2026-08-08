using System.Reflection;
using Microsoft.Extensions.DependencyInjection;

namespace FlashDrop.Cqrs.Abstractions;

public static class ServiceCollectionExtensions
{
    // Called once per service's Program.cs, e.g. AddCqrs(typeof(Program).Assembly).
    // Scans that service's own Application assembly only - a service can never
    // accidentally resolve another service's command handlers, because each
    // service only registers its own.
    public static IServiceCollection AddCqrs(this IServiceCollection services, Assembly applicationAssembly)
    {
        services.AddScoped<IDispatcher, Dispatcher>();

        foreach (var type in applicationAssembly.GetTypes())
        {
            foreach (var iface in type.GetInterfaces())
            {
                if (!iface.IsGenericType) continue;
                var def = iface.GetGenericTypeDefinition();
                if (def == typeof(ICommandHandler<,>) || def == typeof(IQueryHandler<,>))
                    services.AddScoped(iface, type);
            }
        }

        return services;
    }
}
