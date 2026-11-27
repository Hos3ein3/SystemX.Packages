namespace SystemX.SharedKernel.Events;

/// <summary>
/// Specifies when a domain event handler executes relative to the persistence transaction commit.
/// </summary>
public enum DomainEventTiming
{
    /// <summary>
    /// Runs in the same transaction before commit and may mutate other aggregates.
    /// </summary>
    BeforeCommit = 0,

    /// <summary>
    /// Runs after a successful commit and must only publish through the outbox
    /// (<c>IOutboxStore</c> / <see cref="IIntegrationEventDispatcher"/>). No handler may call a message broker directly.
    /// </summary>
    AfterCommit = 1,
}
