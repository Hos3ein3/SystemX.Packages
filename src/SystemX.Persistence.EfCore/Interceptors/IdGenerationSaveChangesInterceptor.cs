using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Metadata;
using SystemX.SharedKernel.Ids;

namespace SystemX.Persistence.EfCore.Interceptors;

/// <summary>
/// Generates client-side primary keys on added entities whose key is empty/default,
/// using SharedKernel <see cref="IIdGenerator{TId}"/> implementations. Never overwrites existing keys
/// and never generates client-side <see cref="int"/> keys.
/// </summary>
public sealed class IdGenerationSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly IIdGenerator<Guid> _guidGenerator;
    private readonly IIdGenerator<string> _stringGenerator;
    private readonly IIdGenerator<long> _longGenerator;
    private readonly IIdGenerator<DateTimeOffset> _dateTimeOffsetGenerator;

    /// <summary>
    /// Initializes a new instance of <see cref="IdGenerationSaveChangesInterceptor"/>.
    /// </summary>
    public IdGenerationSaveChangesInterceptor(
        IIdGenerator<Guid>? guidGenerator = null,
        IIdGenerator<string>? stringGenerator = null,
        IIdGenerator<long>? longGenerator = null,
        IIdGenerator<DateTimeOffset>? dateTimeOffsetGenerator = null)
    {
        _guidGenerator = guidGenerator ?? new GuidV7IdGenerator();
        _stringGenerator = stringGenerator ?? new StringIdGenerator();
        _longGenerator = longGenerator ?? new LongIdGenerator();
        _dateTimeOffsetGenerator = dateTimeOffsetGenerator ?? new DateTimeOffsetIdGenerator();
    }

    /// <inheritdoc />
    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        AssignIds(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        AssignIds(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void AssignIds(DbContext? context)
    {
        if (context is null)
        {
            return;
        }

        foreach (EntityEntry entry in context.ChangeTracker.Entries())
        {
            if (entry.State != EntityState.Added)
            {
                continue;
            }

            IKey? pk = entry.Metadata.FindPrimaryKey();
            if (pk is null || pk.Properties.Count != 1)
            {
                continue;
            }

            IProperty keyProp = pk.Properties[0];
            if (keyProp.ValueGenerated != ValueGenerated.Never)
            {
                continue;
            }

            PropertyEntry propEntry = entry.Property(keyProp.Name);
            Type keyType = keyProp.ClrType;

            if (keyType == typeof(Guid) && propEntry.CurrentValue is Guid g && g == Guid.Empty)
            {
                propEntry.CurrentValue = _guidGenerator.NewId();
            }
            else if (keyType == typeof(string) &&
                     (propEntry.CurrentValue is null || string.IsNullOrWhiteSpace(propEntry.CurrentValue as string)))
            {
                propEntry.CurrentValue = _stringGenerator.NewId();
            }
            else if (keyType == typeof(long) && propEntry.CurrentValue is long l && l == 0L)
            {
                propEntry.CurrentValue = _longGenerator.NewId();
            }
            else if (keyType == typeof(DateTimeOffset) &&
                     propEntry.CurrentValue is DateTimeOffset dto &&
                     dto == default)
            {
                propEntry.CurrentValue = _dateTimeOffsetGenerator.NewId();
            }
        }
    }
}
