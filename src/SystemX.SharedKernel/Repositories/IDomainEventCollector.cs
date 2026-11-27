using System.Collections.Generic;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Events;

namespace SystemX.SharedKernel.Repositories;

/// <summary>
/// Collects pending domain events from tracked aggregates (types implementing <see cref="IHasDomainEvents"/>)
/// and clears them after successful processing.
/// Implemented by the persistence layer.
/// </summary>
public interface IDomainEventCollector
{
    /// <summary>
    /// Collects all pending <see cref="IDomainEvent"/> instances from tracked aggregates.
    /// </summary>
    /// <returns>A read-only list of collected domain events.</returns>
    IReadOnlyList<IDomainEvent> Collect();

    /// <summary>
    /// Clears all collected domain events from the tracked aggregates after successful processing.
    /// </summary>
    void Clear();
}
