# SystemXDbContext & Model Extensions

## What is it
Base `SystemXDbContext`, value converters (`UtcDateTimeOffsetConverter`, `NullableUtcDateTimeOffsetConverter`, `StronglyTypedIdConverter<TId, TValue>`, `StronglyTypedIdComparer<TId, TValue>`, `TenantIdConverter`), tenancy bypass (`ITenantBypass`, `TenantBypassScope`), model extensions (`TenantModelBuilderExtensions`, `SoftDeleteModelBuilderExtensions`, `AuditModelBuilderExtensions`, `ConcurrencyModelBuilderExtensions`, `KeyModelBuilderExtensions`, `EnumModelBuilderExtensions`, `InfrastructureModelBuilderExtensions`), and `QueryableExtensions`.

## Why is it
Automatically applies marker-driven column rules, combined tenant + soft-delete query filters, UTC normalization, and greppable filter opt-outs (`IgnoreTenantFilter`, `IncludeDeleted`, `OnlyDeleted`, `ForTenant`).

## How to use it
1. Derive your `DbContext` from `SystemXDbContext(DbContextOptions)`.
2. Use `ApplyPaging`, `ApplySorting`, `ApplyFiltering`, and `ToPagedResultAsync` for safe `ListRequest` queries.

## Sample
```csharp
Assert.Equal(1, await db.Orders.CountAsync());
Assert.Equal(3, await db.Orders.IgnoreTenantFilter().CountAsync());
Assert.Equal(1, await db.Orders.OnlyDeleted().CountAsync());
```

Related types: `SystemXDbContext`, `TenantModelBuilderExtensions`, `SoftDeleteModelBuilderExtensions`, `KeyModelBuilderExtensions`, `QueryableExtensions`.
