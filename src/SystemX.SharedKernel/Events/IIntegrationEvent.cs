using System;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Represents an integration event published across service boundaries.
/// </summary>
public interface IIntegrationEvent
{
    /// <summary>
    /// Gets the unique identifier of this integration event.
    /// </summary>
    Guid EventId { get; }

    /// <summary>
    /// Gets the UTC timestamp when this integration event was created.
    /// </summary>
    DateTimeOffset OccurredOnUtc { get; }

    /// <summary>
    /// Gets the schema version of this event (defaults to 1).
    /// </summary>
    int EventVersion { get; }

    /// <summary>
    /// Gets the correlation identifier linking related operations across services.
    /// </summary>
    string? CorrelationId { get; }

    /// <summary>
    /// Gets the causation identifier of the command or event that triggered this event.
    /// </summary>
    string? CausationId { get; }

    /// <summary>
    /// Gets the distributed trace identifier.
    /// </summary>
    string? TraceId { get; }

    /// <summary>
    /// Gets the tenant identifier associated with this event, if any.
    /// </summary>
    string? TenantId { get; }
}
