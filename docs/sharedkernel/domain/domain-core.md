# Domain Core

## What is it
Base classes and interfaces for entities (`BaseEntity`, `BaseEntity<TId>`, `IBaseEntity`, `IBaseEntity<TId>`, `IHasKey<TId>`), aggregate roots (`AggregateRoot`, `AggregateRoot<TId>`, `IAggregateRoot`, `IAggregateRoot<TId>`, `IHasDomainEvents`), value objects (`ValueObject`), smart enumerations (`Enumeration<TSelf>`, `Enumeration<TSelf, TId>`), strongly typed IDs (`StronglyTypedId<TValue>`, `IStronglyTypedId<TValue>`), business rules (`IBusinessRule`, `BusinessRuleValidationException`, `BaseDomainException`), and assembly-scanning markers (`IDomainService`, `IFactory<T>`, `IPolicy`).

## Why is it
Domain models need identity-based equality for entities, structural equality for value objects, safe domain event collection without exposing `TId` to persistence interceptors (`IHasDomainEvents`), and explicit business rule checks.

## How to use it
1. Inherit `AggregateRoot` (Guid key) or `AggregateRoot<TId>` (custom key) for aggregate roots.
2. Call `CheckRule(rule)` before mutating state and `AddDomainEvent(evt)` after state changes.
3. Inherit `ValueObject` and yield atomic components in `GetEqualityComponents()`.
4. Inherit `Enumeration<TSelf>` for smart enums with `public static readonly` fields.

## Sample
```csharp
FixedClock clock = new();
OrderAggregate order = new(Guid.NewGuid());
order.Place(clock);

IHasDomainEvents hasEvents = order;
Assert.Single(hasEvents.DomainEvents);
hasEvents.ClearDomainEvents();
```

Related types: `BaseEntity`, `AggregateRoot`, `IHasDomainEvents`, `ValueObject`, `Enumeration<TSelf>`, `IBusinessRule`, `StronglyTypedId<TValue>`.
