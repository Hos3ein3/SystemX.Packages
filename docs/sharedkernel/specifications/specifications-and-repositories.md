# Specifications & Repositories

## What is it
Storage-neutral query specifications (`ISpecification<T>`, `ISpecification<T, TResult>`, `ISingleResultSpecification<T>`, `Specification<T>`, `Specification<T, TResult>`, `SpecificationExtensions`, `SortSpec<T>`, `FieldMap<T>`, `ListSpecification<T>`, `ISpecificationEvaluator`) and repository/persistence contracts (`IReadRepository<TEntity>`, `IRepository<TAggregate>`, `IUnitOfWork`, `ITransactionalUnitOfWork`, `IUnitOfWorkTransaction`, `IDomainEventCollector`).

## Why is it
Encapsulates query criteria, sorting, paging, and filter opt-outs using `System.Linq.Expressions` without referencing `IQueryable`, EF Core, or MongoDB. `IUnitOfWork` stays small; stores without transactions implement only `IUnitOfWork`, while transactional stores implement `ITransactionalUnitOfWork`. `IDomainEventCollector` collects events from tracked `IHasDomainEvents` aggregates and clears them after successful processing.

## How to use it
1. Inherit `Specification<T>` or `Specification<T, TResult>` and configure `Where`, `OrderBy`, `Paginate`, `Search`, and `Include`.
2. Use `FieldMap<T>` + `ListSpecification<T>.From(request, map)` to safely translate API `ListRequest` filters and sorts.
3. Inject `IReadRepository<T>`, `IRepository<T>`, and `IUnitOfWork` in application handlers.

## Sample
```csharp
Specification<Item> activeAndExpensive = active.And(expensive);
Func<Item, bool> andFn = activeAndExpensive.Criteria[0].Compile();
Assert.Equal([2], items.Where(andFn).Select(x => x.Id));
```

Related types: `Specification<T>`, `FieldMap<T>`, `ListSpecification<T>`, `IReadRepository<TEntity>`, `IRepository<TAggregate>`, `IUnitOfWork`.
