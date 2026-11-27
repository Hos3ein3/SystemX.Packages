# Querying Models

## What is it
Storage-neutral paging, sorting, and filtering DTOs: `PageRequest`, `SortDirection`, `SortDescriptor`, `FilterOperator`, `FilterLogic`, `FilterDescriptor`, `FilterGroup`, `ListRequest`, `CursorRequest`, `PagedResult<T>`, `ColumnInfo`, `ListResult<T>`, and `CursorResult<T>`.

## Why is it
Provides consistent, clamped pagination and structured filter/sort contracts between APIs, application handlers, and `ListSpecification<T>`.

## How to use it
1. Accept `ListRequest` (or `PageRequest` / `CursorRequest`) in query contracts.
2. Return `PagedResult<T>`, `ListResult<T>`, or `CursorResult<T>`.

## Sample
```csharp
PagedResult<int> page = new()
{
    Items = [1, 2, 3],
    PageNumber = 2,
    PageSize = 3,
    TotalCount = 10,
};
PagedResult<string> mapped = page.Map(x => $"#{x}");
```

Related types: `PageRequest`, `ListRequest`, `PagedResult<T>`, `ListResult<T>`, `CursorRequest`, `CursorResult<T>`.
