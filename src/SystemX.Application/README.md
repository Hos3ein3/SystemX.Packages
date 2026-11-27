# SystemX.Application

Application-layer CQRS dispatchers, transactional command handlers, validation service, and Scrutor pipeline decorators built on `SystemX.SharedKernel`.

## Registration

```csharp
services.AddSystemX().AddApplication(o =>
{
    o.MaxDomainEventDepth = 10;
    o.ValidateAllRequests = false;
}, typeof(SomeHandler).Assembly);
// later: .AddPersistenceEfCore(...), .AddInMemoryMessaging()
```

`AddApplication` declares a required dependency on `SystemXModules.Persistence` via `RequireModule`; call `serviceProvider.ValidateSystemXRegistrations()` at startup to verify all required modules are registered.

## Command Handler Modes

| Mode | Base Class | When to use |
| --- | --- | --- |
| 1. Transaction + Save + Rollback | `TransactionSaveRollbackCommandHandler` | Default for domain commands that mutate aggregates, emit domain/outbox events, and need automatic rollback + exception mapping. |
| 2. Transaction + Save | `TransactionSaveCommandHandler` | Commands needing a transaction and automatic save/commit, where exceptions should propagate without custom mapping. |
| 3. Transaction (Manual Save) | `TransactionCommandHandler` | Multi-step commands that call `UnitOfWork.SaveChangesAsync` explicitly multiple times within one transaction. |
| 4. No Transaction | `NoTransactionCommandHandler` | Non-transactional commands (external APIs, notifications, or stores without transactions). |

## Decorator Pipeline Order

Applied outer-to-inner via Scrutor `Decorate`:

1. `LoggingCommandDecorator` / `LoggingQueryDecorator` (outermost; omits `IPersonalData` bodies)
2. `TelemetryCommandDecorator` / `TelemetryQueryDecorator` (`ActivitySource` + `Meter`)
3. `AuthorizationCommandDecorator` / `AuthorizationQueryDecorator` (`[RequirePermission]`)
4. `ValidationCommandDecorator` / `ValidationQueryDecorator` (`IValidationService`)
5. `IdempotencyCommandDecorator` (commands only) / `CachingQueryDecorator` (queries only)
6. Concrete handler

Toggle individual decorators via `ApplicationOptions.Enable*Decorator` in `AddSystemXApplication`.

## Documentation

See the [Application documentation index](../../docs/application/index.md).
