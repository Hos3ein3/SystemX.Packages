# Decorators & Registration

## What is it
Scrutor open-generic pipeline decorators (`LoggingCommandDecorator`, `TelemetryCommandDecorator`, `AuthorizationCommandDecorator`, `ValidationCommandDecorator`, `IdempotencyCommandDecorator`, `LoggingQueryDecorator`, `TelemetryQueryDecorator`, `AuthorizationQueryDecorator`, `ValidationQueryDecorator`, `CachingQueryDecorator`), `[RequirePermission]`, `ApplicationOptions`, `SystemXBuilderExtensions.AddApplication`, `SystemXBuilderExtensions.AddApplicationFromAssemblyContaining<T>`, `HandlerDependencyValidator`, and `AssemblyRef`.

## Why is it
Applies cross-cutting concerns in a deterministic outer-to-inner order (`Logging -> Telemetry -> Authorization -> Validation -> Idempotency/Caching -> Handler`) without MediatR.

## How to use it
1. Call `services.AddSystemX().AddApplication(options => ..., assemblies)` in composition root.
2. Use `HandlerDependencyValidator.FindMissingDependencies(services)` in DI tests.

## Sample
```csharp
services.AddSystemX().AddApplication(assemblies: typeof(DecoratorChainTests).Assembly);
ICommandHandler<CreateSecretOrder, string> resolved = sp.GetRequiredService<ICommandHandler<CreateSecretOrder, string>>();
Assert.IsType<LoggingCommandDecorator<CreateSecretOrder, string>>(resolved);
```

Related types: `SystemXBuilderExtensions`, `ApplicationOptions`, `HandlerDependencyValidator`, `RequirePermissionAttribute`, `LoggingCommandDecorator<TCommand, TResponse>`, `IdempotencyCommandDecorator<TCommand, TResponse>`, `CachingQueryDecorator<TQuery, TResponse>`.
