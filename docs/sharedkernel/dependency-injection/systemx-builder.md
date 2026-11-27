# SystemX Builder

## What is it
Module-aware DI builder and startup validation in `SystemX.SharedKernel.DependencyInjection`: `ISystemXBuilder`, `ISystemXModuleRegistry`, `SystemXModules`, `SystemXOptions`, `ServiceCollectionExtensions.AddSystemX`, `SystemXBuilderExtensions` (`TryBeginModule`, `RequireModule`, `Configure<TOptions>`), `ISystemXValidator`, `SystemXConfigurationException`, and `ServiceProviderExtensions.ValidateSystemXRegistrations`.

## Why is it
Ensures repeated `AddSystemX()` / `AddXxx()` calls are idempotent and thread-safe, and lets modules declare required peer modules without coupling to ASP.NET or hosting abstractions.

## How to use it
1. Call `services.AddSystemX(o => ...)` to obtain the singleton-backed `ISystemXBuilder`.
2. Chain module extensions (`AddApplication(...)`, etc.).
3. Call `serviceProvider.ValidateSystemXRegistrations()` at host startup.

## Sample
```csharp
ServiceCollection services = new();
ISystemXBuilder builder = services.AddSystemX(o => o.ApplicationName = "Billing");
builder.Configure<CustomOptions>(o => o.Retries = 5);
```

Related types: `ISystemXBuilder`, `ISystemXModuleRegistry`, `SystemXModules`, `SystemXOptions`, `ISystemXValidator`, `SystemXConfigurationException`.
