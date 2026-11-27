# SaveChanges Interceptors

## What is it
Ordered EF Core interceptors (`InterceptorOrder`, `TenantSaveChangesInterceptor`, `IdGenerationSaveChangesInterceptor`, `ConcurrencyTokenSaveChangesInterceptor`, `SoftDeleteSaveChangesInterceptor`, `AuditSaveChangesInterceptor`, `PersistenceDiagnosticsInterceptor`).

## Why is it
Keeps `SystemXDbContext` free of `SaveChanges` overrides while enforcing tenant isolation, client-side key generation, concurrency tokens, soft deletes, audit stamping via `IClock`/`ICurrentUser`, and PII-safe slow-command logging.

## How to use it
1. Register via `AddEfCorePersistence<TContext>(...)` (uses `AddDbContext`, not pooling).
2. Enable or disable individual interceptors via `PersistenceOptions`.

## Sample
```csharp
TestOrder order = new() { Code = "ORD-1", Amount = 50m };
await db.Orders.AddAsync(order);
await db.SaveChangesAsync();

Assert.NotEqual(Guid.Empty, order.Id);
Assert.Equal("t1", order.TenantId);
```

Related types: `InterceptorOrder`, `TenantSaveChangesInterceptor`, `IdGenerationSaveChangesInterceptor`, `SoftDeleteSaveChangesInterceptor`, `AuditSaveChangesInterceptor`.
