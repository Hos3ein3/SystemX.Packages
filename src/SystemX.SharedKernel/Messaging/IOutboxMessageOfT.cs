using System;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Markers;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Transactional outbox message contract with optimistic concurrency (<see cref="IConcurrency"/>).
/// </summary>
/// <typeparam name="TId">The message identifier type.</typeparam>
public interface IOutboxMessage<TId> : IHasKey<TId>, IConcurrency
{
    /// <summary>Gets the logical or assembly-qualified event type name.</summary>
    string Type { get; }

    /// <summary>Gets the serialized event payload.</summary>
    string Payload { get; }

    /// <summary>Gets the UTC timestamp when the event occurred.</summary>
    DateTimeOffset OccurredOnUtc { get; }

    /// <summary>Gets the UTC timestamp when the message was successfully processed, if any.</summary>
    DateTimeOffset? ProcessedOnUtc { get; }

    /// <summary>Gets the number of failed dispatch attempts.</summary>
    int RetryCount { get; }

    /// <summary>Gets the last error message, if any.</summary>
    string? Error { get; }

    /// <summary>Gets the current outbox status.</summary>
    OutboxStatus Status { get; }

    /// <summary>Gets the correlation identifier, if any.</summary>
    string? CorrelationId { get; }

    /// <summary>Gets the causation identifier, if any.</summary>
    string? CausationId { get; }

    /// <summary>Gets the distributed trace identifier, if any.</summary>
    string? TraceId { get; }

    /// <summary>Gets the tenant identifier, if any.</summary>
    string? TenantId { get; }

    /// <summary>Gets the event schema version.</summary>
    int EventVersion { get; }

    /// <summary>Gets the earliest UTC timestamp for the next retry attempt, if scheduled.</summary>
    DateTimeOffset? NextAttemptOnUtc { get; }
}
