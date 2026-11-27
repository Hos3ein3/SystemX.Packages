# Dispatching & Exceptions

## What is it
DI-backed CQRS and domain event dispatchers (`ICommandDispatcher`, `CommandDispatcher`, `IQueryDispatcher`, `QueryDispatcher`, `DomainEventDispatcher`) plus exception-to-error mapping (`IExceptionToErrorMapper`, `DomainExceptionMapper`, `CompositeExceptionToErrorMapper`, `ApplicationErrors`).

## Why is it
Dispatches commands, queries, and `BeforeCommit`/`AfterCommit` domain events without MediatR, caching handler delegates and enforcing a configurable `MaxDomainEventDepth` (default 10).

## How to use it
1. Inject `ICommandDispatcher` or `IQueryDispatcher` and call `DispatchAsync(...)`.
2. Register custom `IExceptionToErrorMapper` implementations for persistence-specific exceptions.

## Sample
```csharp
CompositeExceptionToErrorMapper composite = new([new DomainExceptionMapper(), new TimeoutMapper()]);
Assert.True(composite.TryMap(new BaseDomainException("Domain err", "D.Err"), out Error? e1));
Assert.Equal("D.Err", e1.Code);
```

Related types: `ICommandDispatcher`, `IQueryDispatcher`, `DomainEventDispatcher`, `IExceptionToErrorMapper`, `ApplicationErrors`.
