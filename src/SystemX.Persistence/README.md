# SystemX.Persistence

Provider-neutral persistence abstractions, options, exception classification, seeding, and initialization contracts for SystemX.

## What is Registered (`AddPersistence`)

- `PersistenceOptions` with `PersistenceOptionsValidator` (`IValidateOptions<PersistenceOptions>`)
- `IPersistenceExceptionClassifier` (`DefaultPersistenceExceptionClassifier` via `TryAddSingleton`)
- `IExceptionToErrorMapper` (`PersistenceExceptionMapper` added to `IEnumerable<IExceptionToErrorMapper>`)

## Quick Start

```csharp
services.AddSystemX()
    .AddApplication(o => o.MaxDomainEventDepth = 10, typeof(SomeHandler).Assembly)
    .AddPersistence(o => o.DefaultSchema = "app");
```

## Documentation

See the [Persistence documentation index](../../docs/persistence/index.md).
