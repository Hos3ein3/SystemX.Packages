using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SystemX.Persistence.EfCore.Extensions;
using SystemX.Persistence.EfCore.Tenancy;
using SystemX.Persistence.Exceptions;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Tenancy;

namespace SystemX.Persistence.EfCore.Interceptors;

/// <summary>
/// Stamps <c>TenantId</c> on added <see cref="IRowTenant{TTenantId}"/> entities and blocks
/// cross-tenant writes or <c>TenantId</c> mutations unless <see cref="ITenantBypass"/> is active.
/// </summary>
public sealed class TenantSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ITenantProvider _tenantProvider;
    private readonly ITenantBypass? _tenantBypass;

    /// <summary>
    /// Initializes a new instance of <see cref="TenantSaveChangesInterceptor"/>.
    /// </summary>
    public TenantSaveChangesInterceptor(
        ITenantProvider tenantProvider,
        ITenantBypass? tenantBypass = null)
    {
        _tenantProvider = tenantProvider ?? throw new ArgumentNullException(nameof(tenantProvider));
        _tenantBypass = tenantBypass;
    }

    /// <inheritdoc />
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        EnforceTenancy(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        EnforceTenancy(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void EnforceTenancy(DbContext? context)
    {
        if (context is null || (_tenantBypass?.IsBypassed ?? false))
        {
            return;
        }

        string? currentTenant = _tenantProvider.HasTenant ? _tenantProvider.Current?.Id.Value : null;

        foreach (EntityEntry entry in context.ChangeTracker.Entries())
        {
            if (!TenantModelBuilderExtensions.IsRowTenant(entry.Entity.GetType()))
            {
                continue;
            }

            if (entry.State is not (EntityState.Added or EntityState.Modified or EntityState.Deleted))
            {
                continue;
            }

            PropertyEntry tenantProp = entry.Property(nameof(IRowTenant.TenantId));
            string? entityTenant = tenantProp.CurrentValue switch
            {
                string s => s,
                TenantId tid => tid.Value,
                _ => null,
            };

            if (entry.State == EntityState.Added)
            {
                if (string.IsNullOrWhiteSpace(entityTenant))
                {
                    if (string.IsNullOrWhiteSpace(currentTenant))
                    {
                        throw new TenantMismatchException(
                            $"Cannot insert tenant-scoped entity '{entry.Entity.GetType().Name}' without an active tenant or explicit TenantId.");
                    }

                    tenantProp.CurrentValue = tenantProp.Metadata.ClrType == typeof(TenantId)
                        ? new TenantId(currentTenant)
                        : currentTenant;
                }
                else if (!string.IsNullOrWhiteSpace(currentTenant) &&
                         !string.Equals(entityTenant, currentTenant, StringComparison.Ordinal))
                {
                    throw new TenantMismatchException(
                        $"Entity '{entry.Entity.GetType().Name}' has TenantId '{entityTenant}' which does not match active tenant '{currentTenant}'.");
                }
            }
            else
            {
                if (tenantProp.IsModified)
                {
                    object? original = tenantProp.OriginalValue;
                    if (!Equals(original, tenantProp.CurrentValue))
                    {
                        throw new TenantMismatchException(
                            $"Cannot modify TenantId on existing entity '{entry.Entity.GetType().Name}'.");
                    }
                }

                if (!string.IsNullOrWhiteSpace(currentTenant) &&
                    !string.Equals(entityTenant, currentTenant, StringComparison.Ordinal))
                {
                    throw new TenantMismatchException(
                        $"Cannot modify or delete entity '{entry.Entity.GetType().Name}' belonging to another tenant.");
                }
            }
        }
    }
}
