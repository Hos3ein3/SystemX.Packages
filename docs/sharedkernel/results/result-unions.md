# Result Unions & Errors

## What is it
C# 15 `union` result types (`Result`, `Result<T>`), case types (`Ok`, `Ok<T>`, `Failure`), structured `Error` record, `ErrorType` enum, `ErrorCodes` catalog, and `ResultExtensions` (`Match`, `Map`, `Bind`, `Tap`, `Ensure`, `Combine`, `TryGetValue`, `ValueOrDefault`, `ValueOrThrow`, plus async variants).

## Why is it
`Result` and `Result<T>` represent expected domain/validation failures without exception overhead, while exceptions remain reserved for programming errors and broken invariants.

## How to use it
1. Return `Result.Success()`, `Result<T>.Success(value)`, or implicitly return a `T` or `Error`.
2. Chain or match results using `Match`, `Map`, `Bind`, `Ensure`, and `Tap`.

## Sample
```csharp
Result<int> ok = 42;
Result<int> fail = Error.Validation(ErrorCodes.Common.Validation, "Bad input");

string matchedOk = ok.Match(v => $"ok:{v}", errs => $"err:{errs.Count}");
string matchedFail = fail.Match(v => $"ok:{v}", errs => $"err:{errs[0].Code}");
```

### C# 15 `union` Notes & Limitations
- Type unions (`public union Result(Ok, Failure);`) work natively with `Value` pattern matching and implicit conversions from case types and `Error`.
- Static factory methods (`Success`, `Fail`) and `IsSuccess`/`IsFailure` properties compile inside the `union` body; functional helpers (`Match`, `Map`, `Bind`) live in `ResultExtensions` for clean generic type inference.
- `System.Text.Json` serialization of `union` types requires custom converters if serialized directly across wire boundaries.

Related types: `Result`, `Result<T>`, `Ok`, `Ok<T>`, `Failure`, `Error`, `ErrorType`, `ErrorCodes`, `ResultExtensions`.
