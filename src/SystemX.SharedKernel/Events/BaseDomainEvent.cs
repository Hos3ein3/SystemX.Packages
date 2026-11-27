using System;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Events;

/// <summary>
/// Base record for domain events, assigning a unique <see cref="EventId"/> and UTC timestamp via <see cref="IClock"/>.
/// </summary>
public abstract record BaseDomainEvent : IDomainEvent
{
    /// <summary>
    /// Initializes a new instance of <see cref="BaseDomainEvent"/> using the specified clock (or <see cref="SystemClock.Instance"/>).
    /// </summary>
    /// <param name="clock">The clock used to stamp <see cref="OccurredOnUtc"/>. Defaults to <see cref="SystemClock.Instance"/>.</param>
    protected BaseDomainEvent(IClock? clock = null)
    {
        EventId = Guid.NewGuid();
        OccurredOnUtc = (clock ?? SystemClock.Instance).UtcNow;
    }

    /// <inheritdoc />
    public Guid EventId { get; init; }

    /// <inheritdoc />
    public DateTimeOffset OccurredOnUtc { get; init; }
}
