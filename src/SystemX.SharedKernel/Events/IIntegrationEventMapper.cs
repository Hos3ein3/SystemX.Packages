using System.Collections.Generic;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Maps an internal <see cref="IDomainEvent"/> to zero or more external <see cref="IIntegrationEvent"/> instances
/// so internal domain events do not leak outside the service boundary.
/// </summary>
/// <typeparam name="TDomainEvent">The domain event type to map.</typeparam>
public interface IIntegrationEventMapper<in TDomainEvent>
    where TDomainEvent : IDomainEvent
{
    /// <summary>
    /// Maps the specified domain event into integration events.
    /// </summary>
    /// <param name="domainEvent">The domain event.</param>
    /// <returns>Zero or more integration events.</returns>
    IEnumerable<IIntegrationEvent> Map(TDomainEvent domainEvent);
}
