# Command & Query Handlers

## What is it
Base classes for command handlers (`BaseCommandHandler`, `TransactionSaveRollbackCommandHandler`, `TransactionSaveCommandHandler`, `TransactionCommandHandler`, `NoTransactionCommandHandler` and their `<TCommand, TResponse>` counterparts), query handlers (`BaseQueryHandler<TQuery, TResponse>`, `BaseListQueryHandler<TQuery, TEntity, TDto>`), and `AppContext`.

## Why is it
Standardizes transaction boundaries, `DomainEventPipeline` (`BeforeCommit` dispatch, transactional outbox writing, `SaveChangesAsync`, commit, `AfterCommit` dispatch, and event clearing), and read-only list querying.

## How to use it
1. Inherit one of the four command handler modes depending on transaction needs.
2. Inherit `BaseQueryHandler` or `BaseListQueryHandler` for read-only queries.

## Sample
```csharp
Result<string> result = await handler.HandleAsync(new CreateOrderCommand(false, false, false));
Assert.Equal("ORD-1", result.ValueOrThrow());
Assert.Equal(["BeginTransaction", "SaveChanges", "Commit", "Dispose"], uow.Calls);
```

Related types: `TransactionSaveRollbackCommandHandler<TCommand, TResponse>`, `TransactionSaveCommandHandler<TCommand>`, `TransactionCommandHandler<TCommand, TResponse>`, `NoTransactionCommandHandler<TCommand>`, `BaseQueryHandler<TQuery, TResponse>`, `BaseListQueryHandler<TQuery, TEntity, TDto>`.
