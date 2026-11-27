using System;
using System.Linq;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Entry point for registering SystemX on an <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Initializes SystemX on <paramref name="services"/> and returns the <see cref="ISystemXBuilder"/>.
    /// Calling this method multiple times returns the same builder instance without duplicating registrations.
    /// </summary>
    public static ISystemXBuilder AddSystemX(
        this IServiceCollection services,
        Action<SystemXOptions>? configure = null)
    {
        Guard.Against.Null(services);

        ServiceDescriptor? existingDescriptor = services.FirstOrDefault(
            d => d.ServiceType == typeof(ISystemXBuilder) && d.ImplementationInstance is ISystemXBuilder);

        if (existingDescriptor?.ImplementationInstance is ISystemXBuilder existingBuilder)
        {
            if (configure is not null)
            {
                services.Configure(configure);
            }

            return existingBuilder;
        }

        SystemXModuleRegistry registry = new();
        registry.TryRegister(SystemXModules.SharedKernel);

        SystemXBuilder builder = new(services, registry);

        services.AddOptions<SystemXOptions>();
        if (configure is not null)
        {
            services.Configure(configure);
        }

        services.AddSingleton<ISystemXModuleRegistry>(registry);
        services.AddSingleton<ISystemXValidator>(registry);
        services.AddSingleton<ISystemXBuilder>(builder);
        services.TryAddSingleton<IClock>(SystemClock.Instance);

        return builder;
    }
}
