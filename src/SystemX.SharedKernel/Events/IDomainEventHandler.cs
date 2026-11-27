using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Handles a specific type of <see cref="IDomainEvent"/>.
/// </summary>
/// <typeparam name="TEvent">The domain event type.</typeparam>
/// <remarks>
/// <see cref="DomainEventTiming.BeforeCommit"/> handlers run in the same transaction and may modify other aggregates.
/// <see cref="DomainEventTiming.AfterCommit"/> handlers run after a successful commit and must only publish through the outbox.
/// No handler may call a message broker directly.
/// </remarks>
public interface IDomainEventHandler<in TEvent>
    where TEvent : IDomainEvent
{
    /// <summary>
    /// Gets the transaction timing phase in which this handler executes.
    /// </summary>
    DomainEventTiming Timing { get; }

    /// <summary>
    /// Handles the domain event.
    /// </summary>
    /// <param name="domainEvent">The event instance.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    ValueTask HandleAsync(TEvent domainEvent, CancellationToken cancellationToken = default);
}
