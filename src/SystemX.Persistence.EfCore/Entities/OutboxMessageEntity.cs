using System;
using SystemX.SharedKernel.Messaging;

namespace SystemX.Persistence.EfCore.Entities;

/// <summary>
/// EF Core persistence entity for <see cref="IOutboxMessage"/>.
/// </summary>
public sealed class OutboxMessageEntity : IOutboxMessage
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <inheritdoc />
    public string Type { get; set; } = string.Empty;

    /// <inheritdoc />
    public string Payload { get; set; } = string.Empty;

    /// <inheritdoc />
    public DateTimeOffset OccurredOnUtc { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? ProcessedOnUtc { get; set; }

    /// <inheritdoc />
    public int RetryCount { get; set; }

    /// <inheritdoc />
    public string? Error { get; set; }

    /// <inheritdoc />
    public OutboxStatus Status { get; set; }

    /// <inheritdoc />
    public string? CorrelationId { get; set; }

    /// <inheritdoc />
    public string? CausationId { get; set; }

    /// <inheritdoc />
    public string? TraceId { get; set; }

    /// <inheritdoc />
    public string? TenantId { get; set; }

    /// <inheritdoc />
    public int EventVersion { get; set; } = 1;

    /// <inheritdoc />
    public DateTimeOffset? NextAttemptOnUtc { get; set; }

    /// <inheritdoc />
    public string ConcurrencyToken { get; set; } = string.Empty;

    /// <summary>Gets or sets the optimistic lease lock token held by an outbox processor.</summary>
    public string? LockToken { get; set; }

    /// <summary>Gets or sets the UTC timestamp until which the current lease is valid.</summary>
    public DateTimeOffset? LockedUntilUtc { get; set; }
}
