# Context & Multi-Tenancy

## What is it
Caller identity and correlation contracts (`ICurrentUser`, `ICurrentUser<TUserId>`, `AnonymousCurrentUser`, `ICurrentClient`, `ICurrentClient<TClientId>`, `NoCurrentClient`, `ICorrelationContext`) and multi-tenancy abstractions (`TenantId`, `TenancyModel`, `TenantInfo`, `ITenantProvider`, `ITenantStore`, `ITenantResolver`, `ITenantConnectionResolver`, `ITenantContextSetter`, `NoTenantProvider`).

## Why is it
Decouples domain/application code from ASP.NET `HttpContext` and `ClaimsPrincipal`, redacts connection strings in `TenantInfo.ToString()`, and supports `None`, `Row`, `Schema`, and `Database` tenancy models.

## How to use it
1. Read caller identity from `ICurrentUser` (audit fields fall back to a system user when unauthenticated).
2. Read tenant metadata from `ITenantProvider` and resolve secrets via `ITenantConnectionResolver`.
3. Use `ITenantContextSetter.BeginScope(...)` and `ICorrelationContext.BeginScope(...)` in background jobs and tests.

## Sample
```csharp
TenantInfo info = new(
    Id: "tenant-1",
    Name: "Acme Corp",
    Model: TenancyModel.Database,
    Identifier: "acme",
    ConnectionString: "Server=prod;Password=super-secret-password;");

Assert.Contains("ConnectionString = ***", info.ToString());
```

Related types: `ICurrentUser`, `ICurrentClient`, `ICorrelationContext`, `TenantId`, `TenantInfo`, `TenancyModel`, `ITenantProvider`.
