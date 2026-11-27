using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SystemX.Persistence.EfCore.Converters;
using SystemX.Persistence.EfCore.Extensions;
using SystemX.Persistence.EfCore.Tenancy;
using SystemX.Persistence.Options;
using SystemX.SharedKernel.Tenancy;

namespace SystemX.Persistence.EfCore;

/// <summary>
/// Base <see cref="DbContext"/> for SystemX applications.
/// Resolves optional SystemX services from EF Core's internal service provider, applies marker-driven
/// conventions and query filters, and configures infrastructure tables when enabled.
/// Save-time behaviors live in interceptors, not in <see cref="DbContext.SaveChanges()"/> overrides.
/// </summary>
public abstract class SystemXDbContext : DbContext
{
    private readonly ITenantProvider? _tenantProvider;
    private readonly ITenantBypass? _tenantBypass;
    private readonly PersistenceOptions _persistenceOptions;

    /// <summary>
    /// Initializes a new instance of <see cref="SystemXDbContext"/>.
    /// </summary>
    protected SystemXDbContext(DbContextOptions options)
        : base(options)
    {
        IServiceProvider? appSp = options.FindExtension<CoreOptionsExtension>()?.ApplicationServiceProvider;
        _tenantProvider = appSp?.GetService<ITenantProvider>();
        _tenantBypass = appSp?.GetService<ITenantBypass>();
        _persistenceOptions = appSp?.GetService<IOptions<PersistenceOptions>>()?.Value
                              ?? new PersistenceOptions();
    }

    /// <summary>
    /// Gets the active tenant identifier for EF Core query filters (evaluated per context instance).
    /// </summary>
    public string CurrentTenantId => _tenantProvider?.HasTenant == true
        ? _tenantProvider.Current?.Id.Value ?? string.Empty
        : string.Empty;

    /// <summary>
    /// Gets a value indicating whether row-level tenant filtering is currently bypassed.
    /// </summary>
    public bool IsTenantFilterBypassed =>
        !_persistenceOptions.EnableMultiTenancy ||
        (_tenantBypass?.IsBypassed ?? false) ||
        (_tenantProvider is null or NoTenantProvider) ||
        !_tenantProvider.HasTenant;

    /// <inheritdoc />
    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        base.ConfigureConventions(configurationBuilder);

        if (_persistenceOptions.UseUtcDateTimeOffset)
        {
            configurationBuilder.Properties<DateTimeOffset>().HaveConversion<UtcDateTimeOffsetConverter>();
            configurationBuilder.Properties<DateTimeOffset?>().HaveConversion<NullableUtcDateTimeOffsetConverter>();
        }

        configurationBuilder.Properties<decimal>().HavePrecision(18, 2);
        configurationBuilder.Properties<decimal?>().HavePrecision(18, 2);
        configurationBuilder.Properties<TenantId>().HaveConversion<TenantIdConverter>().HaveMaxLength(128);
    }

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);

        modelBuilder.ConfigureKeys();
        modelBuilder.ConfigureAuditColumns();
        modelBuilder.ConfigureConcurrency();

        if (_persistenceOptions.StoreEnumsAsStrings)
        {
            modelBuilder.ConfigureEnumsAsStrings();
        }

        if (_persistenceOptions.EnableMultiTenancy)
        {
            modelBuilder.ApplyTenantQueryFilter(this, _persistenceOptions.EnableSoftDelete);
        }
        else if (_persistenceOptions.EnableSoftDelete)
        {
            modelBuilder.ApplySoftDeleteQueryFilter();
        }

        if (_persistenceOptions.EnableInfrastructureTables)
        {
            string schema = _persistenceOptions.DefaultSchema;
            modelBuilder.ConfigureOutbox(schema);
            modelBuilder.ConfigureInbox(schema);
            modelBuilder.ConfigureIdempotency(schema);
        }
    }
}
