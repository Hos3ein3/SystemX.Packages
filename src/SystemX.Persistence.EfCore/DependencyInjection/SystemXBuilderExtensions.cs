using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using SystemX.Persistence.DependencyInjection;
using SystemX.Persistence.EfCore.Events;
using SystemX.Persistence.EfCore.Exceptions;
using SystemX.Persistence.EfCore.Initialization;
using SystemX.Persistence.EfCore.Interceptors;
using SystemX.Persistence.EfCore.Repositories;
using SystemX.Persistence.EfCore.Stores;
using SystemX.Persistence.EfCore.Tenancy;
using SystemX.Persistence.EfCore.UnitOfWork;
using SystemX.Persistence.Exceptions;
using SystemX.Persistence.Initialization;
using SystemX.Persistence.Options;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Idempotency;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;

namespace SystemX.Persistence.EfCore.DependencyInjection;

/// <summary>
/// <see cref="ISystemXBuilder"/> registration extensions for <c>SystemX.Persistence.EfCore</c>.
/// </summary>
public static class SystemXBuilderExtensions
{
    /// <summary>
    /// Registers <typeparamref name="TContext"/>, marker-driven interceptors, EF Core repositories,
    /// unit of work, domain event collector, outbox/inbox/idempotency stores, and exception classification.
    /// Uses <c>AddDbContext</c> (not pooling) so scoped interceptors and context state work safely.
    /// </summary>
    public static ISystemXBuilder AddEfCorePersistence<TContext>(
        this ISystemXBuilder builder,
        Action<IServiceProvider, DbContextOptionsBuilder> configureDb,
        Action<PersistenceOptions>? configure = null)
        where TContext : SystemXDbContext
    {
        Guard.Against.Null(builder);
        Guard.Against.Null(configureDb);

        builder.AddPersistence(configure);

        if (!builder.TryBeginModule(PersistenceNames.EfCoreModule))
        {
            return builder;
        }

        PersistenceOptions options = new();
        configure?.Invoke(options);

        IServiceCollection services = builder.Services;

        services.TryAddSingleton<IClock>(SystemClock.Instance);
        services.TryAddScoped<ITenantProvider>(_ => NoTenantProvider.Instance);
        services.TryAddSingleton<IIdGenerator<Guid>>(sp => new GuidV7IdGenerator(sp.GetService<IClock>()));
        services.TryAddSingleton<IIdGenerator<string>>(sp => new StringIdGenerator(sp.GetService<IClock>()));
        services.TryAddSingleton<IIdGenerator<long>>(sp => new LongIdGenerator(clock: sp.GetService<IClock>()));
        services.TryAddSingleton<IIdGenerator<DateTimeOffset>>(sp => new DateTimeOffsetIdGenerator(sp.GetService<IClock>()));

        services.TryAddScoped<ITenantBypass, TenantBypassScope>();

        if (options.EnableMultiTenancy)
        {
            services.TryAddScoped<TenantSaveChangesInterceptor>();
        }

        if (options.EnableIdGeneration)
        {
            services.TryAddScoped<IdGenerationSaveChangesInterceptor>();
        }

        if (options.EnableConcurrencyTokens)
        {
            services.TryAddScoped<ConcurrencyTokenSaveChangesInterceptor>();
        }

        if (options.EnableSoftDelete)
        {
            services.TryAddScoped<SoftDeleteSaveChangesInterceptor>();
        }

        if (options.EnableAudit)
        {
            services.TryAddScoped<AuditSaveChangesInterceptor>();
        }

        services.TryAddScoped<PersistenceDiagnosticsInterceptor>();

        services.AddDbContext<TContext>((sp, dbOptions) =>
        {
            configureDb(sp, dbOptions);

            PersistenceOptions resolvedOptions = sp.GetService<IOptions<PersistenceOptions>>()?.Value ?? options;
            List<(int Order, IInterceptor Interceptor)> interceptors = [];

            if (resolvedOptions.EnableMultiTenancy)
            {
                AddIfRegistered<TenantSaveChangesInterceptor>(sp, InterceptorOrder.Tenant, interceptors);
            }

            if (resolvedOptions.EnableIdGeneration)
            {
                AddIfRegistered<IdGenerationSaveChangesInterceptor>(sp, InterceptorOrder.IdGeneration, interceptors);
            }

            if (resolvedOptions.EnableConcurrencyTokens)
            {
                AddIfRegistered<ConcurrencyTokenSaveChangesInterceptor>(sp, InterceptorOrder.ConcurrencyToken, interceptors);
            }

            if (resolvedOptions.EnableSoftDelete)
            {
                AddIfRegistered<SoftDeleteSaveChangesInterceptor>(sp, InterceptorOrder.SoftDelete, interceptors);
            }

            if (resolvedOptions.EnableAudit)
            {
                AddIfRegistered<AuditSaveChangesInterceptor>(sp, InterceptorOrder.Audit, interceptors);
            }

            AddIfRegistered<PersistenceDiagnosticsInterceptor>(sp, InterceptorOrder.Diagnostics, interceptors);

            if (interceptors.Count > 0)
            {
                dbOptions.AddInterceptors(interceptors.OrderBy(i => i.Order).Select(i => i.Interceptor));
            }
        });

        services.TryAddScoped<DbContext>(sp => sp.GetRequiredService<TContext>());

        services.TryAddScoped(typeof(IReadRepository<>), typeof(EfReadRepository<>));
        services.TryAddScoped(typeof(IRepository<>), typeof(EfRepository<>));

        services.TryAddScoped<EfUnitOfWork>();
        services.TryAddScoped<ITransactionalUnitOfWork>(sp => sp.GetRequiredService<EfUnitOfWork>());
        services.TryAddScoped<IUnitOfWork>(sp => sp.GetRequiredService<EfUnitOfWork>());

        if (options.DomainEventCollection)
        {
            services.TryAddScoped<IDomainEventCollector, EfDomainEventCollector>();
        }

        services.TryAddScoped<IOutboxStore, EfOutboxStore>();
        services.TryAddScoped<IInboxStore, EfInboxStore>();
        services.TryAddScoped<IIdempotencyStore, EfIdempotencyStore>();
        services.TryAddScoped<IDatabaseInitializer, EfDatabaseInitializer>();

        services.Replace(ServiceDescriptor.Singleton<IPersistenceExceptionClassifier, EfExceptionClassifier>());

        return builder;
    }

    /// <summary>
    /// Scans <paramref name="assembly"/> via Scrutor and registers custom repository classes
    /// deriving from <see cref="EfReadRepository{TEntity}"/> or <see cref="EfRepository{TAggregate}"/>.
    /// </summary>
    public static ISystemXBuilder AddEfCoreRepositoriesFor(this ISystemXBuilder builder, Assembly assembly)
    {
        Guard.Against.Null(builder);
        Guard.Against.Null(assembly);

        builder.Services.Scan(scan => scan
            .FromAssemblies(assembly)
            .AddClasses(classes => classes
                .AssignableTo(typeof(EfReadRepository<>))
                .Where(t => !t.IsAbstract && !t.IsGenericTypeDefinition), publicOnly: false)
            .AsImplementedInterfaces()
            .WithScopedLifetime());

        return builder;
    }

    private static void AddIfRegistered<TInterceptor>(
        IServiceProvider sp,
        int order,
        List<(int Order, IInterceptor Interceptor)> list)
        where TInterceptor : class, IInterceptor
    {
        TInterceptor? interceptor = sp.GetService<TInterceptor>();
        if (interceptor is not null)
        {
            list.Add((order, interceptor));
        }
    }
}
