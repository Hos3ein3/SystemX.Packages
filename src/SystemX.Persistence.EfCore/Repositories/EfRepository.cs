using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Repositories;

namespace SystemX.Persistence.EfCore.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IRepository{TAggregate}"/>.
/// Stages changes on the <see cref="DbContext"/> without calling <c>SaveChanges</c>.
/// </summary>
/// <typeparam name="TAggregate">The aggregate root type.</typeparam>
public class EfRepository<TAggregate> : EfReadRepository<TAggregate>, IRepository<TAggregate>
    where TAggregate : class, IAggregateRoot
{
    /// <summary>
    /// Initializes a new instance of <see cref="EfRepository{TAggregate}"/>.
    /// </summary>
    public EfRepository(DbContext dbContext)
        : base(dbContext)
    {
    }

    /// <inheritdoc />
    public virtual async ValueTask AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        await DbSet.AddAsync(aggregate, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Stages multiple aggregates for insertion.
    /// </summary>
    public virtual async ValueTask AddRangeAsync(
        IEnumerable<TAggregate> aggregates,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(aggregates);
        await DbSet.AddRangeAsync(aggregates, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public virtual void Update(TAggregate aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        DbSet.Update(aggregate);
    }

    /// <inheritdoc />
    public virtual void Remove(TAggregate aggregate)
    {
        ArgumentNullException.ThrowIfNull(aggregate);
        DbSet.Remove(aggregate);
    }
}
