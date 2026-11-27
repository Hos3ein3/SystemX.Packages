using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Dispatches domain events to registered <see cref="IDomainEventHandler{TEvent}"/> implementations for a given timing phase.
/// </summary>
public interface IDomainEventDispatcher
{
    /// <summary>
    /// Dispatches the specified domain events to handlers matching <paramref name="timing"/>.
    /// </summary>
    /// <param name="domainEvents">The domain events to dispatch.</param>
    /// <param name="timing">The transaction timing phase (<see cref="DomainEventTiming.BeforeCommit"/> or <see cref="DomainEventTiming.AfterCommit"/>).</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    ValueTask DispatchAsync(
        IEnumerable<IDomainEvent> domainEvents,
        DomainEventTiming timing,
        CancellationToken cancellationToken = default);
}
