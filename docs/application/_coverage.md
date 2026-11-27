# SystemX.Application Public Type Coverage Matrix

| Type | Code | Tests (green) | Doc | In graph |
| --- | --- | --- | --- | --- |
| `AssemblyRef` | `src/SystemX.Application/AssemblyRef.cs` | Yes (ArchTests) | `docs/application/decorators/decorators-and-registration.md` | Yes |
| `AppContext` | `src/SystemX.Application/Context/AppContext.cs` | Yes (`Handlers/`) | `docs/application/handlers/command-and-query-handlers.md` | Yes |
| `ApplicationErrors` | `src/SystemX.Application/Errors/ApplicationErrors.cs` | Yes (`Dispatching/`, `Decorators/`) | `docs/application/dispatching/dispatching.md` | Yes |
| `IExceptionToErrorMapper`, `DomainExceptionMapper`, `CompositeExceptionToErrorMapper` | `src/SystemX.Application/Exceptions/*.cs` | Yes (`Exceptions/`) | `docs/application/dispatching/dispatching.md` | Yes |
| `ApplicationOptions`, `FluentValidationOptions` | `src/SystemX.Application/Options/*.cs` | Yes (`Validation/`, `Dispatching/`) | `docs/application/validation/validation.md` | Yes |
| `ICommandDispatcher`, `CommandDispatcher`, `IQueryDispatcher`, `QueryDispatcher`, `DomainEventDispatcher` | `src/SystemX.Application/Dispatching/*.cs` | Yes (`Dispatching/`, `Decorators/`) | `docs/application/dispatching/dispatching.md` | Yes |
| `IValidationService`, `ValidationService`, `RuleBuilderExtensions`, `PageRequestValidator`, `SortDescriptorValidator`, `FilterDescriptorValidator`, `ListRequestValidator<T>` | `src/SystemX.Application/Validation/*.cs` | Yes (`Validation/`) | `docs/application/validation/validation.md` | Yes |
| `BaseCommandHandler<TCommand>`, `BaseCommandHandler<TCommand, TResponse>`, `TransactionSaveRollbackCommandHandler*`, `TransactionSaveCommandHandler*`, `TransactionCommandHandler*`, `NoTransactionCommandHandler*`, `BaseQueryHandler<TQuery, TResponse>`, `BaseListQueryHandler<TQuery, TEntity, TDto>` | `src/SystemX.Application/Handlers/*.cs` | Yes (`Handlers/`) | `docs/application/handlers/command-and-query-handlers.md` | Yes |
| `RequirePermissionAttribute` | `src/SystemX.Application/Security/RequirePermissionAttribute.cs` | Yes (`Decorators/`) | `docs/application/decorators/decorators-and-registration.md` | Yes |
| `Logging*Decorator*`, `Telemetry*Decorator*`, `Authorization*Decorator*`, `Validation*Decorator*`, `Idempotency*Decorator*`, `CachingQueryDecorator<TQuery, TResponse>` | `src/SystemX.Application/Decorators/*.cs` | Yes (`Decorators/`) | `docs/application/decorators/decorators-and-registration.md` | Yes |
| `SystemXBuilderExtensions`, `HandlerDependencyValidator` | `src/SystemX.Application/DependencyInjection/*.cs` | Yes (`DependencyInjection/`, `Decorators/`) | `docs/application/decorators/decorators-and-registration.md` | Yes |
