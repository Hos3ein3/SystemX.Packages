using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Handles an incoming <see cref="IIntegrationEvent"/>.
/// </summary>
/// <typeparam name="TEvent">The integration event type.</typeparam>
public interface IIntegrationEventHandler<in TEvent>
    where TEvent : IIntegrationEvent
{
    /// <summary>
    /// Handles the integration event.
    /// </summary>
    /// <param name="integrationEvent">The event instance.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    ValueTask HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken = default);
}
