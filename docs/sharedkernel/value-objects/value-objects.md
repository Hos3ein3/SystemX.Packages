# Value Objects (Experimental)

## What is it
Immutable, validated domain value objects marked `[Experimental("SX0001")]`: `Currency`, `Money`, `Email`, `PhoneNumber`, `DateRange`, `Percentage`, and `Address`.

## Why is it
Encapsulates common validation, normalization, invariant-culture formatting, and currency-safe arithmetic.

## How to use it
1. Call `Create(...)` to receive a `Result<T>` for untrusted input, or `From(...)` for trusted input.
2. Suppress diagnostic `SX0001` while this namespace is experimental.

## Sample
```csharp
Money a = Money.From(10.5m, Currency.Eur);
Money b = Money.From(4.5m, Currency.Eur);
Assert.Equal(15.0m, (a + b).Amount);
Assert.Equal("10.50 EUR", a.ToString());
```

Related types: `Currency`, `Money`, `Email`, `PhoneNumber`, `DateRange`, `Percentage`, `Address`, `ValueObject`.
