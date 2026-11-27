using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Domain;

namespace SystemX.SharedKernel.Repositories;

/// <summary>
/// Storage-neutral read/write repository contract for aggregate roots.
/// </summary>
/// <typeparam name="TAggregate">The aggregate root type.</typeparam>
public interface IRepository<TAggregate> : IReadRepository<TAggregate>
    where TAggregate : class, IAggregateRoot
{
    /// <summary>
    /// Stages a new aggregate for insertion.
    /// </summary>
    ValueTask AddAsync(TAggregate aggregate, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an existing aggregate as modified.
    /// </summary>
    void Update(TAggregate aggregate);

    /// <summary>
    /// Stages an aggregate for removal (or soft deletion when <c>ISoftDelete</c> is implemented).
    /// </summary>
    void Remove(TAggregate aggregate);
}
