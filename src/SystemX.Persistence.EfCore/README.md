# SystemX.Persistence.EfCore

Entity Framework Core implementation of SystemX persistence contracts, marker-driven interceptors, query filters, repositories, unit of work, and transactional outbox/inbox/idempotency stores.

## Quick Start

```csharp
services.AddSystemX()
    .AddApplication(o => o.MaxDomainEventDepth = 10, typeof(SomeHandler).Assembly)
    .AddEfCorePersistence<AppDbContext>((sp, db) =>
        db.UseNpgsql(configuration.GetConnectionString("Default")));
```

## What is Registered (`AddEfCorePersistence<TContext>`)

- Calls `AddPersistence` and registers `TContext` with `AddDbContext` (not pooling, because scoped interceptors are used)
- Interceptors in `InterceptorOrder`: `Tenant`, `IdGeneration`, `ConcurrencyToken`, `SoftDelete`, `Audit`, `Diagnostics`
- Open-generic repositories: `IReadRepository<>` (`EfReadRepository<>`) and `IRepository<>` (`EfRepository<>`)
- `EfUnitOfWork` as both `ITransactionalUnitOfWork` and `IUnitOfWork` (same scoped instance)
- `EfDomainEventCollector` (`IDomainEventCollector`)
- `EfOutboxStore`, `EfInboxStore`, `EfIdempotencyStore`, `EfDatabaseInitializer`, and `EfExceptionClassifier`

## SaveChanges Interceptors

| Order | Interceptor | Marker | Behavior |
| --- | --- | --- | --- |
| 100 | `TenantSaveChangesInterceptor` | `IRowTenant<T>` | Stamps `TenantId` on Added; blocks cross-tenant writes unless `ITenantBypass` is active. |
| 200 | `IdGenerationSaveChangesInterceptor` | `IHasKey<T>` | Generates empty `Guid` (v7), `string`, `long`, or `DateTimeOffset` keys on Added. Never overwrites existing keys or generates `int` keys. |
| 300 | `ConcurrencyTokenSaveChangesInterceptor` | `IConcurrency` | Regenerates `ConcurrencyToken` on Added and Modified (`IRowVersion` is database-generated). |
| 400 | `SoftDeleteSaveChangesInterceptor` | `ISoftDelete<T>` | Converts `Deleted` to `Modified` and stamps `IsDeleted`, `DeletedOnUtc`, `DeletedBy` (does not cascade to child entities). |
| 500 | `AuditSaveChangesInterceptor` | `ICreateAudit<T>`, `IModifyAudit<T>` | Stamps `Created*` on Added and `Modified*` on Modified using `IClock` and `ICurrentUser` (with `SystemUserFallback`). |
| 600 | `PersistenceDiagnosticsInterceptor` | All commands | Logs commands slower than `SlowCommandThreshold` without logging SQL parameter values. |

> **Note on `DomainEventSaveChangesInterceptor`**: Intentionally omitted. Domain events are collected by `EfDomainEventCollector` and dispatched by `SystemX.Application`'s `DomainEventPipeline` (`BeforeCommit` and `AfterCommit`).

## Query Filter Rules

- `SystemXDbContext` combines `IRowTenant` and `ISoftDelete` into a single `HasQueryFilter` expression per entity, reading `CurrentTenantId` and `IsTenantFilterBypassed` per context instance.
- Bypass filters explicitly with `IgnoreTenantFilter()`, `IncludeDeleted()`, `OnlyDeleted()`, or `ForTenant(tenantId)`.

## Bulk Operations Warning

- EF Core's `ExecuteUpdateAsync` and `ExecuteDeleteAsync` bypass `SaveChangesInterceptor`s.
- Use `QueryableExtensions.ExecuteSoftDeleteAsync(...)` for bulk soft-deletes.

## Execution Strategy & Transactions

- Providers configured with retry-on-failure (`EnableRetryOnFailure`) require user-started transactions to run inside `IExecutionStrategy.ExecuteAsync`. Use `EfUnitOfWork.ExecuteInStrategyAsync(...)` when wrapping `Application` command handlers that use `BeginTransactionAsync`.

## Migrations

- Infrastructure table configurations (`OutboxMessages`, `InboxMessages`, `IdempotencyRecords`) are applied automatically by `SystemXDbContext.OnModelCreating` when `EnableInfrastructureTables` is `true`, so your host migrations include them.
- Add an `IDesignTimeDbContextFactory<AppDbContext>` in your host/migrations project and run `dotnet ef migrations add InitialCreate`.

## Documentation

See the [Persistence documentation index](../../docs/persistence/index.md).
