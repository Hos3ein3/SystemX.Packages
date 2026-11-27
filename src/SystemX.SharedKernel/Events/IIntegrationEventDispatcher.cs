using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Publishes integration events (typically via the outbox in the infrastructure layer).
/// </summary>
public interface IIntegrationEventDispatcher
{
    /// <summary>
    /// Dispatches a single integration event.
    /// </summary>
    ValueTask DispatchAsync(IIntegrationEvent integrationEvent, CancellationToken cancellationToken = default);

    /// <summary>
    /// Dispatches a batch of integration events.
    /// </summary>
    ValueTask DispatchAsync(IEnumerable<IIntegrationEvent> integrationEvents, CancellationToken cancellationToken = default);
}
