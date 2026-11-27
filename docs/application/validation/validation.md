# Validation

## What is it
Unified validation service (`IValidationService`, `ValidationService`) combining FluentValidation `IValidator<T>` and SharedKernel `IRequestValidator<T>`, configured via `FluentValidationOptions`, plus `RuleBuilderExtensions`, `PageRequestValidator`, `SortDescriptorValidator`, `FilterDescriptorValidator`, and `ListRequestValidator<T>`.

## Why is it
Runs all validators for a request, deduplicates errors, strips `attemptedValue` metadata for `IPersonalData` types, and returns `Result` failures with `ErrorType.Validation` instead of throwing.

## How to use it
1. Define `AbstractValidator<T>` or `IRequestValidator<T>` classes in your application assembly.
2. Mark requests with `IValidatedRequest` (or enable `ApplicationOptions.ValidateAllRequests`).

## Sample
```csharp
Result result = await svc.ValidateAsync(new NonPiiRequest(""));
Assert.True(result.IsFailure);
IReadOnlyList<Error> errors = result.GetErrors();
Assert.Equal(2, errors.Count);
```

Related types: `IValidationService`, `ValidationService`, `FluentValidationOptions`, `RuleBuilderExtensions`, `ListRequestValidator<T>`.
