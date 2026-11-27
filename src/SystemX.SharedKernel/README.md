# SystemX.SharedKernel

Reusable, storage-neutral DDD, CQRS, Result (C# 15 union), Specification, Guard, and Multi-Tenancy building blocks for .NET 11.

## Design Rules

- Zero dependencies on EF Core, MongoDB, ASP.NET, MediatR, FluentValidation, or any message broker.
- `Result` / `Result<T>` represent expected domain or validation failures; exceptions represent programming errors or broken invariants (`Guard`, `BaseDomainException`).
- All time access uses `IClock` (`SystemClock.Instance` in production, `FixedClock` in tests). Direct calls to `DateTime.Now` / `DateTime.UtcNow` are banned at compile time.

## Quick Usage

```csharp
// Entity & Aggregate
public sealed class Order : AggregateRoot
{
    public Result Place(IClock clock)
    {
        AddDomainEvent(new OrderPlaced(Id, clock));
        return Result.Success();
    }
}

// Guard & Result
Result<Email> email = Email.Create("alice@example.com");
string output = email.Match(
    onSuccess: e => e.Value,
    onFailure: errors => errors[0].Code);
```

## Entity Lifecycle Markers

- **`ISoftDelete`**: The row is logically removed from the system (deleted) and excluded from normal queries.
- **`IArchivable`**: The row is finished work kept for reading, but excluded from normal active lists.
- **`IHiddenEntity`**: The row exists and is active, but is hidden from normal users and visible only to privileged callers.

## Marker Conflict Rules

Use `MarkerConflicts.FindConflicts(typeof(TEntity))` to validate entity marker combinations at startup or in architecture tests.

| Marker | Must NOT be combined with |
| --- | --- |
| `IOnlyInsertEntity` | `IModifyAudit<>`, `ISoftDelete<>`, `IArchivable<>`, `IConcurrency`, `IRowVersion`, `IVersioned`, `IOnlyModifyEntity` |
| `IOnlyModifyEntity` | `ISoftDelete<>`, `IOnlyInsertEntity` |
| `IRowVersion` | `IConcurrency` |

## Domain Event Dispatch Timing

- **`DomainEventTiming.BeforeCommit`**: Handlers run in the same transaction before commit and may mutate other aggregates.
- **`DomainEventTiming.AfterCommit`**: Handlers run after a successful commit and must only publish through the outbox (`IOutboxStore` / `IIntegrationEventDispatcher`).
- No domain event handler may call a message broker directly.

## Persistence Contracts

- **`IUnitOfWork`** stays small (`SaveChangesAsync`). Stores without transactions implement only `IUnitOfWork`.
- **`ITransactionalUnitOfWork`** extends `IUnitOfWork` with `BeginTransactionAsync` returning `IUnitOfWorkTransaction` (`CommitAsync`, `RollbackAsync`, `IsCompleted`).
- **`IDomainEventCollector`** collects pending `IDomainEvent` instances from tracked `IHasDomainEvents` aggregates and clears them after successful processing.

## Rules for Module Authors (`ISystemXBuilder`)

1. Module extension methods must target `ISystemXBuilder`: `public static ISystemXBuilder AddXxx(this ISystemXBuilder builder, ...)`.
2. Use `builder.Services` internally.
3. Always call `builder.TryBeginModule(moduleName)` first and return early if `false`.
4. Use `TryAdd*` for services the user may replace.
5. Never register the same service twice; always return `builder`.
6. Call `builder.RequireModule(requiredModule, requiredBy)` for cross-module dependencies and validate at startup with `serviceProvider.ValidateSystemXRegistrations()`.

## Documentation

See the [documentation index](../../docs/sharedkernel/index.md) for detailed guides on each area.
