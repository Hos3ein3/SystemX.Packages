# Infrastructure Contracts

## What is it
Storage-neutral interfaces and enums for Auditing (`IAuditEntry`, `IAuditWriter`, `AuditAction`), Idempotency (`IIdempotentRequest`, `IIdempotencyRecord`, `IIdempotencyStore`, `IdempotencyStatus`), Outbox/Inbox Messaging (`IOutboxMessage`, `IOutboxMessage<TId>`, `IInboxMessage`, `IInboxMessage<TId>`, `OutboxStatus`, `IOutboxStore`, `IInboxStore`, `IOutboxProcessor`, `IInboxProcessor`, `IMessageSerializer`, `IIntegrationEventTypeRegistry`), Caching (`ICacheService`, `ICacheEntryOptions`), Locking (`IDistributedLock`), and Sagas (`[Experimental("SX0002")]`: `ISagaState`, `ISagaStore`, `ISagaStep`, `SagaStatus`).

## Why is it
Defines clean boundaries in `SystemX.SharedKernel` so application and domain layers can depend on contracts without pulling in persistence, cache, or broker implementations.

## How to use it
1. Depend on these interfaces in application handlers or behaviors.
2. Implement them in dedicated infrastructure/persistence packages.

## Sample
```csharp
// Implemented by infrastructure layers; verified by SharedKernelArchitectureTests
// to have zero concrete implementations inside SystemX.SharedKernel.
```

Related types: `IAuditWriter`, `IIdempotencyStore`, `IOutboxStore`, `IInboxStore`, `ICacheService`, `IDistributedLock`, `ISagaState`.
