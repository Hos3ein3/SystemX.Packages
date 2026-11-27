using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using SystemX.Persistence.Options;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Time;

namespace SystemX.Persistence.EfCore.Interceptors;

/// <summary>
/// Stamps <c>CreatedOnUtc</c>/<c>CreatedBy</c> on Added entities and <c>ModifiedOnUtc</c>/<c>ModifiedBy</c>
/// on Modified entities. Never alters creation fields on Modified entries.
/// </summary>
public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IClock _clock;
    private readonly ICurrentUser? _currentUser;
    private readonly string _systemFallback;

    /// <summary>
    /// Initializes a new instance of <see cref="AuditSaveChangesInterceptor"/>.
    /// </summary>
    public AuditSaveChangesInterceptor(
        IClock clock,
        ICurrentUser? currentUser = null,
        IOptions<PersistenceOptions>? options = null)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _currentUser = currentUser;
        _systemFallback = options?.Value.SystemUserFallback ?? "system";
    }

    /// <inheritdoc />
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        StampAudit(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        StampAudit(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void StampAudit(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        DateTimeOffset now = _clock.UtcNow;
        string actor = _currentUser?.IsAuthenticated == true && !string.IsNullOrWhiteSpace(_currentUser.Id)
            ? _currentUser.Id
            : _systemFallback;

        foreach (EntityEntry entry in context.ChangeTracker.Entries())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified))
            {
                continue;
            }

            Type clrType = entry.Entity.GetType();
            bool hasCreate = HasMarker(clrType, typeof(ICreateAudit<>));
            bool hasModify = HasMarker(clrType, typeof(IModifyAudit<>));

            if (entry.State == EntityState.Added && hasCreate)
            {
                entry.Property(nameof(ICreateAudit.CreatedOnUtc)).CurrentValue = now;
                PropertyEntry createdBy = entry.Property(nameof(ICreateAudit.CreatedBy));
                if (createdBy.Metadata.ClrType == typeof(string) &&
                    string.IsNullOrWhiteSpace(createdBy.CurrentValue as string))
                {
                    createdBy.CurrentValue = actor;
                }
            }

            if (entry.State == EntityState.Modified)
            {
                if (hasCreate)
                {
                    entry.Property(nameof(ICreateAudit.CreatedOnUtc)).IsModified = false;
                    entry.Property(nameof(ICreateAudit.CreatedBy)).IsModified = false;
                }

                if (hasModify)
                {
                    entry.Property(nameof(IModifyAudit.ModifiedOnUtc)).CurrentValue = now;
                    PropertyEntry modifiedBy = entry.Property(nameof(IModifyAudit.ModifiedBy));
                    if (modifiedBy.Metadata.ClrType == typeof(string))
                    {
                        modifiedBy.CurrentValue = actor;
                    }
                }
            }
        }
    }

    private static bool HasMarker(Type type, Type openGeneric)
        => Array.Exists(type.GetInterfaces(), i => i.IsGenericType && i.GetGenericTypeDefinition() == openGeneric);
}
