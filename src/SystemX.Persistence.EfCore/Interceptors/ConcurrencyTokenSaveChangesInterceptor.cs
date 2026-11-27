using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Markers;

namespace SystemX.Persistence.EfCore.Interceptors;

/// <summary>
/// Generates a fresh <see cref="IConcurrency.ConcurrencyToken"/> on Added and Modified entities.
/// </summary>
public sealed class ConcurrencyTokenSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IIdGenerator<string> _tokenGenerator;

    /// <summary>
    /// Initializes a new instance of <see cref="ConcurrencyTokenSaveChangesInterceptor"/>.
    /// </summary>
    public ConcurrencyTokenSaveChangesInterceptor(IIdGenerator<string>? tokenGenerator = null)
    {
        _tokenGenerator = tokenGenerator ?? new StringIdGenerator();
    }

    /// <inheritdoc />
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        StampTokens(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        StampTokens(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void StampTokens(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (EntityEntry<IConcurrency> entry in context.ChangeTracker.Entries<IConcurrency>())
        {
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                entry.Property(nameof(IConcurrency.ConcurrencyToken)).CurrentValue = _tokenGenerator.NewId();
            }
        }
    }
}
