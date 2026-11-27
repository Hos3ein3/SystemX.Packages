# Repositories, UnitOfWork & Stores

## What is it
EF Core implementations of SharedKernel contracts: `SpecificationEvaluator`, `EfReadRepository<TEntity>`, `EfRepository<TAggregate>`, `EfUnitOfWork`, `EfUnitOfWorkTransaction`, `EfDomainEventCollector`, `EfOutboxStore`, `EfInboxStore`, `EfIdempotencyStore`, `OutboxMessageEntity`, `InboxMessageEntity`, `IdempotencyRecordEntity`, their configurations, `EfExceptionClassifier`, `EfDatabaseInitializer`, and `SystemXBuilderExtensions.AddEfCorePersistence`.

## Why is it
Provides storage-neutral repository and transactional outbox/inbox/idempotency implementations without coupling to a specific database provider.

## How to use it
1. Register `services.AddSystemX().AddEfCorePersistence<AppDbContext>((sp, db) => db.UseSqlite(...))`.
2. Inject `IRepository<T>`, `IReadRepository<T>`, and `ITransactionalUnitOfWork` in Application handlers.

## Sample
```csharp
await using IUnitOfWorkTransaction tx = await uow.BeginTransactionAsync();
await writeRepo.AddAsync(o1);
await uow.SaveChangesAsync();
await tx.CommitAsync();
```

Related types: `EfReadRepository<TEntity>`, `EfRepository<TAggregate>`, `EfUnitOfWork`, `EfDomainEventCollector`, `EfOutboxStore`, `EfInboxStore`, `EfIdempotencyStore`.
