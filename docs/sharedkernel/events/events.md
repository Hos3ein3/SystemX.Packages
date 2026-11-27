# Events

## What is it
Contracts and base records for internal domain events (`IDomainEvent`, `BaseDomainEvent`, `DomainEventTiming`, `IDomainEventDispatcher`, `IDomainEventHandler<TEvent>`) and cross-service integration events (`IIntegrationEvent`, `BaseIntegrationEvent`, `IIntegrationEventMapper<TDomainEvent>`, `IIntegrationEventDispatcher`, `IIntegrationEventHandler<TEvent>`).

## Why is it
Separates in-transaction domain reactions (`BeforeCommit`) from outbox-backed integration publishing (`AfterCommit`) so internal domain events never leak across service boundaries.

## How to use it
1. Inherit `BaseDomainEvent(clock)` for domain events and `BaseIntegrationEvent(clock)` for integration events.
2. Implement `IDomainEventHandler<TEvent>` with `DomainEventTiming.BeforeCommit` or `DomainEventTiming.AfterCommit`.
3. Map domain events to integration events using `IIntegrationEventMapper<TDomainEvent>`.

## Sample
```csharp
Assert.Equal(0, (int)DomainEventTiming.BeforeCommit);
Assert.Equal(1, (int)DomainEventTiming.AfterCommit);
```

Related types: `IDomainEvent`, `BaseDomainEvent`, `DomainEventTiming`, `IIntegrationEvent`, `BaseIntegrationEvent`, `IIntegrationEventMapper<TDomainEvent>`.
