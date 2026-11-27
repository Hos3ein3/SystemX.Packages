using System.Collections.Generic;
using SystemX.SharedKernel.Events;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Exposes domain events raised by an aggregate so a persistence interceptor can collect and clear them without knowing <c>TId</c>.
/// </summary>
public interface IHasDomainEvents
{
    /// <summary>
    /// Gets the read-only collection of pending domain events.
    /// </summary>
    IReadOnlyCollection<IDomainEvent> DomainEvents { get; }

    /// <summary>
    /// Clears all pending domain events.
    /// </summary>
    void ClearDomainEvents();
}
