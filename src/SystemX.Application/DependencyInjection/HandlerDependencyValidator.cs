using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.Extensions.DependencyInjection;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Guards;

namespace SystemX.Application.DependencyInjection;

/// <summary>
/// Diagnostic helper for tests to detect registered handlers with missing DI dependencies.
/// </summary>
public static class HandlerDependencyValidator
{
    private static readonly Type[] HandlerServiceDefinitions =
    [
        typeof(ICommandHandler<>),
        typeof(ICommandHandler<,>),
        typeof(IQueryHandler<,>),
        typeof(IDomainEventHandler<>),
        typeof(IIntegrationEventHandler<>),
    ];

    /// <summary>
    /// Inspects all registered handler descriptors in <paramref name="services"/> and returns any
    /// required constructor parameter types that are not registered in <paramref name="services"/>.
    /// </summary>
    public static IReadOnlyList<(Type HandlerType, Type MissingDependency)> FindMissingDependencies(IServiceCollection services)
    {
        Guard.Against.Null(services);

        HashSet<Type> registeredTypes = services.Select(d => d.ServiceType).ToHashSet();
        registeredTypes.Add(typeof(IServiceProvider));

        List<(Type HandlerType, Type MissingDependency)> missing = [];

        foreach (ServiceDescriptor descriptor in services)
        {
            if (!IsHandlerService(descriptor.ServiceType))
            {
                continue;
            }

            Type? implType = descriptor.ImplementationType;
            if (implType is null || implType.IsAbstract)
            {
                continue;
            }

            ConstructorInfo? ctor = implType.GetConstructors(BindingFlags.Public | BindingFlags.Instance)
                .OrderByDescending(c => c.GetParameters().Length)
                .FirstOrDefault();

            if (ctor is null)
            {
                continue;
            }

            foreach (ParameterInfo param in ctor.GetParameters())
            {
                if (param.HasDefaultValue)
                {
                    continue;
                }

                Type paramType = param.ParameterType;
                if (IsRegistered(paramType, registeredTypes))
                {
                    continue;
                }

                missing.Add((implType, paramType));
            }
        }

        return missing;
    }

    private static bool IsHandlerService(Type serviceType)
        => serviceType.IsGenericType && HandlerServiceDefinitions.Contains(serviceType.GetGenericTypeDefinition());

    private static bool IsRegistered(Type paramType, HashSet<Type> registeredTypes)
    {
        if (registeredTypes.Contains(paramType))
        {
            return true;
        }

        if (paramType.IsGenericType)
        {
            Type genericDef = paramType.GetGenericTypeDefinition();
            if (genericDef == typeof(IEnumerable<>) || registeredTypes.Contains(genericDef))
            {
                return true;
            }
        }

        return false;
    }
}
