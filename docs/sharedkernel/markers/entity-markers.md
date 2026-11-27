# Entity Markers

## What is it
Storage-neutral marker interfaces for auditing (`ICreateAudit`, `IModifyAudit`, `IAudit`, `IAuditIgnore`, `IPersonalData`), soft-delete (`ISoftDelete`), tenancy (`IRowTenant`), concurrency (`IRowVersion`, `IConcurrency`, `IVersioned`), ownership (`IOwnedBy<TOwnerId>`, `OwnedByExtensions`), lifecycle (`IActivatable`, `IArchivable`, `IHiddenEntity`, `IExpirable`, `ExpirableExtensions`, `IApprovable`, `ApprovalStatus`), write rules (`IOnlyInsertEntity`, `OnlyInsertEntityException`, `IOnlyModifyEntity`, `OnlyModifyEntityException`, `ISingleRowEntity`, `SingleRowPolicy`, `SingleRowPolicyAttribute`), content (`IHasCode`, `IHasName`, `IHasSlug`, `IOrdered`, `ILocalized<TTranslation>`, `ITranslation`, `LocalizedExtensions`, `ISeedData`, `IHasCorrelation`), and `MarkerConflicts`.

## Why is it
Cross-cutting persistence behaviors (global filters, audit trails, optimistic concurrency, write protection) can inspect these interfaces without coupling domain entities to any ORM or database.

## How to use it
1. Implement the desired marker interfaces on your entity or aggregate.
2. Validate combinations with `MarkerConflicts.FindConflicts(typeof(MyEntity))`.

## Sample
```csharp
IReadOnlyList<(Type First, Type Second)> conflicts = MarkerConflicts.FindConflicts(typeof(ConflictingInsertEntity));
Assert.Equal(3, conflicts.Count);
```

Related types: `ISoftDelete`, `IArchivable`, `IHiddenEntity`, `IOnlyInsertEntity`, `IOnlyModifyEntity`, `MarkerConflicts`.
