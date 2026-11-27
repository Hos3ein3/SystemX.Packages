# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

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
