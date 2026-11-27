# Guards

## What is it
Extensible defensive argument validation via `Guard.Against.X(...)`, `IGuardClause`, and `GuardClauseExtensions`.

## Why is it
Catches invalid arguments (programming errors) early with `[CallerArgumentExpression]`, `[NotNull]`, and `[DoesNotReturn]`, throwing standard `ArgumentNullException`, `ArgumentException`, or `ArgumentOutOfRangeException`.

## How to use it
1. Call `Guard.Against.Null(arg)`, `Guard.Against.NullOrWhiteSpace(str)`, `Guard.Against.PastDate(date, clock)`, etc.
2. Add custom guards as extension methods on `IGuardClause`.

## Sample
```csharp
string name = "Alice";
Assert.Equal("Alice", Guard.Against.NullOrWhiteSpace(name));
```

Related types: `Guard`, `IGuardClause`, `GuardClauseExtensions`, `IClock`.
