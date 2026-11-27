using System;
using System.Linq;
using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using SystemX.Application.Decorators;
using SystemX.Application.Dispatching;
using SystemX.Application.Exceptions;
using SystemX.Application.Options;
using SystemX.Application.Validation;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;

namespace SystemX.Application.DependencyInjection;

/// <summary>
/// <see cref="ISystemXBuilder"/> registration extensions for <c>SystemX.Application</c>.
/// </summary>
public static class SystemXBuilderExtensions
{
    /// <summary>
    /// Registers <c>SystemX.Application</c> dispatchers, validation, handlers, and Scrutor pipeline decorators
    /// on the <see cref="ISystemXBuilder"/>.
    /// </summary>
    /// <param name="builder">The SystemX builder.</param>
    /// <param name="configure">Optional callback to configure <see cref="ApplicationOptions"/>.</param>
    /// <param name="assemblies">Assemblies to scan for handlers, mappers, and validators.</param>
    /// <returns>The <paramref name="builder"/> for chaining.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="assemblies"/> is empty.</exception>
    public static ISystemXBuilder AddApplication(
        this ISystemXBuilder builder,
        Action<ApplicationOptions>? configure = null,
        params Assembly[] assemblies)
    {
        Guard.Against.Null(builder);
        if (assemblies is null || assemblies.Length == 0)
        {
            throw new ArgumentException(
                "At least one assembly must be provided to AddApplication.",
                nameof(assemblies));
        }

        if (!builder.TryBeginModule(SystemXModules.Application))
        {
            return builder;
        }

        builder.RequireModule(SystemXModules.Persistence, requiredBy: SystemXModules.Application);

        ApplicationOptions options = new();
        configure?.Invoke(options);

        builder.Configure<ApplicationOptions>(o =>
        {
            o.MaxDomainEventDepth = options.MaxDomainEventDepth;
            o.ValidateAllRequests = options.ValidateAllRequests;
            o.EnableLoggingDecorator = options.EnableLoggingDecorator;
            o.EnableTelemetryDecorator = options.EnableTelemetryDecorator;
            o.EnableAuthorizationDecorator = options.EnableAuthorizationDecorator;
            o.EnableValidationDecorator = options.EnableValidationDecorator;
            o.EnableIdempotencyDecorator = options.EnableIdempotencyDecorator;
            o.EnableCachingDecorator = options.EnableCachingDecorator;
            o.IdempotencyExpiration = options.IdempotencyExpiration;
            o.FluentValidation.DefaultCascadeMode = options.FluentValidation.DefaultCascadeMode;
            o.FluentValidation.Culture = options.FluentValidation.Culture;
            o.FluentValidation.IncludeWarnings = options.FluentValidation.IncludeWarnings;
        });

        IServiceCollection services = builder.Services;

        services.TryAddSingleton<IClock>(SystemClock.Instance);
        services.TryAddScoped<ICurrentUser>(_ => AnonymousCurrentUser.Instance);
        services.TryAddScoped<ITenantProvider>(_ => NoTenantProvider.Instance);
        services.TryAddScoped<Context.AppContext>();

        services.TryAddScoped<ICommandDispatcher, CommandDispatcher>();
        services.TryAddScoped<IQueryDispatcher, QueryDispatcher>();
        services.TryAddScoped<IDomainEventDispatcher, DomainEventDispatcher>();
        services.TryAddScoped<IValidationService, ValidationService>();
        services.TryAddScoped<IExceptionToErrorMapper, DomainExceptionMapper>();

        Assembly[] distinctAssemblies = assemblies.Distinct().ToArray();

        services.Scan(scan => scan
            .FromAssemblies(distinctAssemblies)
            .AddClasses(classes => classes
                .AssignableToAny(
                    typeof(ICommandHandler<>),
                    typeof(ICommandHandler<,>),
                    typeof(IQueryHandler<,>),
                    typeof(IDomainEventHandler<>),
                    typeof(IIntegrationEventHandler<>),
                    typeof(IIntegrationEventMapper<>),
                    typeof(IRequestValidator<>))
                .Where(t => !t.IsAbstract && !t.IsGenericTypeDefinition), publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        services.AddValidatorsFromAssemblies(distinctAssemblies, ServiceLifetime.Scoped, includeInternalTypes: true);

        ApplyDecorators(services, options);

        return builder;
    }

    /// <summary>
    /// Registers <c>SystemX.Application</c> scanning the assembly containing <typeparamref name="TMarker"/>.
    /// </summary>
    public static ISystemXBuilder AddApplicationFromAssemblyContaining<TMarker>(
        this ISystemXBuilder builder,
        Action<ApplicationOptions>? configure = null)
        => builder.AddApplication(configure, typeof(TMarker).Assembly);

    private static void ApplyDecorators(IServiceCollection services, ApplicationOptions options)
    {
        bool hasVoidCommands = services.Any(d =>
            d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(ICommandHandler<>));
        bool hasTypedCommands = services.Any(d =>
            d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(ICommandHandler<,>));
        bool hasQueries = services.Any(d =>
            d.ServiceType.IsGenericType && d.ServiceType.GetGenericTypeDefinition() == typeof(IQueryHandler<,>));

        // Innermost to outermost so execution order is:
        // Logging -> Telemetry -> Authorization -> Validation -> Idempotency/Caching -> Handler
        if (options.EnableIdempotencyDecorator)
        {
            if (hasVoidCommands)
            {
                services.Decorate(typeof(ICommandHandler<>), typeof(IdempotencyCommandDecorator<>));
            }

            if (hasTypedCommands)
            {
                services.Decorate(typeof(ICommandHandler<,>), typeof(IdempotencyCommandDecorator<,>));
            }
        }

        if (options.EnableCachingDecorator && hasQueries)
        {
            services.Decorate(typeof(IQueryHandler<,>), typeof(CachingQueryDecorator<,>));
        }

        if (options.EnableValidationDecorator)
        {
            if (hasVoidCommands)
            {
                services.Decorate(typeof(ICommandHandler<>), typeof(ValidationCommandDecorator<>));
            }

            if (hasTypedCommands)
            {
                services.Decorate(typeof(ICommandHandler<,>), typeof(ValidationCommandDecorator<,>));
            }

            if (hasQueries)
            {
                services.Decorate(typeof(IQueryHandler<,>), typeof(ValidationQueryDecorator<,>));
            }
        }

        if (options.EnableAuthorizationDecorator)
        {
            if (hasVoidCommands)
            {
                services.Decorate(typeof(ICommandHandler<>), typeof(AuthorizationCommandDecorator<>));
            }

            if (hasTypedCommands)
            {
                services.Decorate(typeof(ICommandHandler<,>), typeof(AuthorizationCommandDecorator<,>));
            }

            if (hasQueries)
            {
                services.Decorate(typeof(IQueryHandler<,>), typeof(AuthorizationQueryDecorator<,>));
            }
        }

        if (options.EnableTelemetryDecorator)
        {
            if (hasVoidCommands)
            {
                services.Decorate(typeof(ICommandHandler<>), typeof(TelemetryCommandDecorator<>));
            }

            if (hasTypedCommands)
            {
                services.Decorate(typeof(ICommandHandler<,>), typeof(TelemetryCommandDecorator<,>));
            }

            if (hasQueries)
            {
                services.Decorate(typeof(IQueryHandler<,>), typeof(TelemetryQueryDecorator<,>));
            }
        }

        if (options.EnableLoggingDecorator)
        {
            if (hasVoidCommands)
            {
                services.Decorate(typeof(ICommandHandler<>), typeof(LoggingCommandDecorator<>));
            }

            if (hasTypedCommands)
            {
                services.Decorate(typeof(ICommandHandler<,>), typeof(LoggingCommandDecorator<,>));
            }

            if (hasQueries)
            {
                services.Decorate(typeof(IQueryHandler<,>), typeof(LoggingQueryDecorator<,>));
            }
        }
    }
}
