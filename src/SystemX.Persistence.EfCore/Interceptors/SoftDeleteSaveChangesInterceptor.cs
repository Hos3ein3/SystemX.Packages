using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Options;
using SystemX.Persistence.EfCore.Extensions;
using SystemX.Persistence.Options;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Time;

namespace SystemX.Persistence.EfCore.Interceptors;

/// <summary>
/// Intercepts <see cref="EntityState.Deleted"/> for <see cref="ISoftDelete{TUserId}"/> entities,
/// converting them to <see cref="EntityState.Modified"/> and stamping <c>IsDeleted</c>,
/// <c>DeletedOnUtc</c>, and <c>DeletedBy</c>.
/// </summary>
public sealed class SoftDeleteSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IClock _clock;
    private readonly ICurrentUser? _currentUser;
    private readonly string _systemFallback;

    /// <summary>
    /// Initializes a new instance of <see cref="SoftDeleteSaveChangesInterceptor"/>.
    /// </summary>
    public SoftDeleteSaveChangesInterceptor(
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
        ApplySoftDelete(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        ApplySoftDelete(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void ApplySoftDelete(DbContext? context)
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
            if (entry.State != EntityState.Deleted ||
                !TenantModelBuilderExtensions.IsSoftDelete(entry.Entity.GetType()))
            {
                continue;
            }

            entry.State = EntityState.Modified;
            entry.Property(nameof(ISoftDelete.IsDeleted)).CurrentValue = true;
            entry.Property(nameof(ISoftDelete.DeletedOnUtc)).CurrentValue = now;

            PropertyEntry deletedByProp = entry.Property(nameof(ISoftDelete.DeletedBy));
            if (deletedByProp.Metadata.ClrType == typeof(string))
            {
                deletedByProp.CurrentValue = actor;
            }
        }
    }
}
