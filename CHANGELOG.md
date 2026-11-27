# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.3.0] - 2026-11-27

### Added
- `SystemX.Persistence` (`0.1.0`): provider-neutral `PersistenceOptions`, `PersistenceOptionsValidator`, `PersistenceNames`, `PersistenceErrors`, `IPersistenceExceptionClassifier`, `PersistenceExceptionMapper`, `IDataSeeder`, `IDatabaseInitializer`, and `AddPersistence`.
- `SystemX.Persistence.EfCore` (`0.1.0`): `SystemXDbContext`, 6 ordered `SaveChanges`/`DbCommand` interceptors, marker-driven `ModelBuilder` & `IQueryable` extensions, `SpecificationEvaluator`, `EfReadRepository`, `EfRepository`, `EfUnitOfWork`, `EfDomainEventCollector`, `EfOutboxStore`, `EfInboxStore`, `EfIdempotencyStore`, `EfExceptionClassifier`, `EfDatabaseInitializer`, and `AddEfCorePersistence`.
- `SystemX.SharedKernel.DependencyInjection`: `ISystemXBuilder`, `ISystemXModuleRegistry`, `SystemXModules`, `SystemXOptions`, `SystemXBuilderExtensions` (`TryBeginModule`, `RequireModule`, `Configure<TOptions>`), `ServiceCollectionExtensions.AddSystemX`, `ISystemXValidator`, `SystemXConfigurationException`, and `ServiceProviderExtensions.ValidateSystemXRegistrations`.
- Updated `SystemX.Application` registration to `AddApplication(this ISystemXBuilder, ...)` and `AddApplicationFromAssemblyContaining<T>(this ISystemXBuilder, ...)`, removing direct `IServiceCollection` registration.

## [0.2.0] - 2026-11-27

### Added
- `ITransactionalUnitOfWork`, `IUnitOfWorkTransaction`, and `IDomainEventCollector` persistence contracts in `SystemX.SharedKernel.Repositories`.
- Architecture test coverage verifying no concrete implementations of the new persistence contracts exist in `SystemX.SharedKernel`.

## [0.1.0] - 2026-11-27

### Added
- Initial release of `SystemX.SharedKernel` targeting `.NET 11` (`net11.0`, C# 15).
- Domain core building blocks: `BaseEntity`, `AggregateRoot`, `ValueObject`, `Enumeration`, `StronglyTypedId`, `IBusinessRule`, and domain exceptions.
- Entity marker interfaces and `MarkerConflicts` validation helper.
- Domain and integration event contracts (`IDomainEvent`, `IIntegrationEvent`, `DomainEventTiming`, `IIntegrationEventMapper`).
- CQRS and pipeline contracts (`ICommand`, `IQuery`, handlers, `IPipelineBehavior`, `PipelineOrder`, `PipelineResultHelper`).
- C# 15 `union` result pattern (`Result`, `Result<T>`, `Ok`, `Ok<T>`, `Failure`, `Error`, `ErrorCodes`, `ResultExtensions`).
- Extensible `Guard.Against` validation clauses.
- Storage-neutral specifications (`Specification`, `FieldMap`, `ListSpecification`) and repository/unit-of-work contracts.
- Paging, sorting, and filtering models (`PageRequest`, `ListRequest`, `PagedResult`, `ListResult`, `CursorResult`).
- Time (`IClock`, `SystemClock`, `FixedClock`) and ID generation (`GuidV7IdGenerator`, `LongIdGenerator`, `StringIdGenerator`).
- Caller context and multi-tenancy abstractions (`ICurrentUser`, `ICurrentClient`, `ICorrelationContext`, `TenantId`, `TenantInfo`, `ITenantProvider`).
- Experimental value objects (`Currency`, `Money`, `Email`, `PhoneNumber`, `DateRange`, `Percentage`, `Address`) and saga contracts (`[Experimental]`).
- Storage-neutral contracts for auditing, idempotency, outbox/inbox messaging, caching, and distributed locking.
- Unit tests (`SystemX.SharedKernel.Tests`) and NetArchTest architecture tests (`SystemX.SharedKernel.ArchitectureTests`).
