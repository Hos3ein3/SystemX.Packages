using System;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Represents a domain event raised within a bounded context when a meaningful state change occurs.
/// </summary>
public interface IDomainEvent
{
    /// <summary>
    /// Gets the unique identifier of this domain event occurrence.
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    /// Gets the UTC timestamp when this domain event occurred.
    /// </summary>
    DateTimeOffset OccurredOnUtc { get; }
}
