using System;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Base record for integration events published across service boundaries.
/// </summary>
public abstract record BaseIntegrationEvent : IIntegrationEvent
{
    /// <summary>
    /// Initializes a new instance of <see cref="BaseIntegrationEvent"/>.
    /// </summary>
    /// <param name="clock">The clock used to stamp <see cref="OccurredOnUtc"/>. Defaults to <see cref="SystemClock.Instance"/>.</param>
    protected BaseIntegrationEvent(IClock? clock = null)
    {
        EventId = Guid.NewGuid();
        OccurredOnUtc = (clock ?? SystemClock.Instance).UtcNow;
    }

    /// <inheritdoc />
    public Guid EventId { get; init; }

    /// <inheritdoc />
    public DateTimeOffset OccurredOnUtc { get; init; }

    /// <inheritdoc />
    public virtual int EventVersion { get; init; } = 1;

    /// <inheritdoc />
    public string? CorrelationId { get; init; }

    /// <inheritdoc />
    public string? CausationId { get; init; }

    /// <inheritdoc />
    public string? TraceId { get; init; }

    /// <inheritdoc />
    public string? TenantId { get; init; }
}
