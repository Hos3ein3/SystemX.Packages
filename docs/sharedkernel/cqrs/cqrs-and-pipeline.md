# CQRS & Pipeline

## What is it
CQRS request and handler contracts (`ICommand`, `ICommand<TResponse>`, `IQuery<TResponse>`, `ICommandHandler<TCommand>`, `ICommandHandler<TCommand, TResponse>`, `IQueryHandler<TQuery, TResponse>`, `IRequestValidator<TRequest>`) and pipeline contracts (`IPipelineBehavior<TRequest, TResponse>`, `RequestHandlerDelegate<TResponse>`, `IValidatedRequest`, `ILoggedRequest`, `ITransactionalRequest`, `ICachedQuery`, `PipelineOrder`, `PipelineResultHelper`).

## Why is it
Provides a MediatR-free, `ValueTask`-based CQRS abstraction where handlers return `Result` / `Result<T>` instead of throwing for expected failures.

## How to use it
1. Define commands/queries implementing `ICommand`, `ICommand<TResponse>`, or `IQuery<TResponse>`.
2. Implement `ICommandHandler<,>` or `IQueryHandler<,>`.
3. Order behaviors using `PipelineOrder` (`Logging < Validation < Idempotency < Transaction`).

## Sample
```csharp
Error err = Error.Validation(ErrorCodes.Common.Validation, "Invalid");
Assert.True(PipelineResultHelper.TryCreateFailure([err], out Result<string> r2));
Assert.True(r2.IsFailure);
```

Related types: `ICommand`, `IQuery<TResponse>`, `IRequestValidator<TRequest>`, `IPipelineBehavior<TRequest, TResponse>`, `PipelineOrder`, `PipelineResultHelper`.
