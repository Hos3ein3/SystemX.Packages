# Provider-Neutral Persistence

## What is it
Provider-neutral persistence options (`PersistenceOptions`, `PersistenceOptionsValidator`), table/module constants (`PersistenceNames`), error codes (`PersistenceErrors`), exception classification (`PersistenceFailure`, `IPersistenceExceptionClassifier`, `DefaultPersistenceExceptionClassifier`, `TenantMismatchException`, `PersistenceExceptionMapper`), seeding/initialization contracts (`IDataSeeder`, `IDatabaseInitializer`), and `SystemXBuilderExtensions.AddPersistence`.

## Why is it
Allows `SystemX.Persistence.EfCore` and future providers (Dapper, Mongo) to share options validation, error mapping, and initialization contracts without duplicating logic.

## How to use it
1. Call `builder.AddPersistence(o => ...)` (or `AddEfCorePersistence` which calls it automatically).
2. Implement `IDataSeeder` for ordered startup seeders.

## Sample
```csharp
PersistenceExceptionMapper mapper = new(new StubClassifier(PersistenceFailure.Concurrency));
Assert.True(mapper.TryMap(new Exception("raw"), out Error? error));
Assert.Equal(PersistenceErrors.ConcurrencyConflict, error.Code);
```

Related types: `PersistenceOptions`, `PersistenceOptionsValidator`, `PersistenceExceptionMapper`, `IDataSeeder`, `IDatabaseInitializer`.
