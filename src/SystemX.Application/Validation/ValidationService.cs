using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SystemX.Application.Errors;
using SystemX.Application.Options;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Validation;

/// <summary>
/// Default <see cref="IValidationService"/> combining FluentValidation <see cref="IValidator{T}"/>
/// and SharedKernel <see cref="IRequestValidator{TRequest}"/> implementations, deduplicating errors
/// and stripping attempted values for <see cref="IPersonalData"/> types.
/// </summary>
public sealed class ValidationService : IValidationService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly FluentValidationOptions _options;

    /// <summary>
    /// Initializes a new instance of <see cref="ValidationService"/>.
    /// </summary>
    public ValidationService(
        IServiceProvider serviceProvider,
        IOptions<ApplicationOptions>? options = null)
    {
        _serviceProvider = Guard.Against.Null(serviceProvider);
        _options = options?.Value.FluentValidation ?? new FluentValidationOptions();
    }

    /// <inheritdoc />
    public async ValueTask<Result> ValidateAsync<T>(T instance, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Error> errors = await GetErrorsAsync(instance, cancellationToken).ConfigureAwait(false);
        return errors.Count == 0 ? Result.Success() : Result.Fail(errors);
    }

    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<Error>> GetErrorsAsync<T>(T instance, CancellationToken cancellationToken = default)
    {
        if (instance is null)
        {
            return [Error.Validation(ApplicationErrors.ValidationFailed, "Request instance cannot be null.")];
        }

        List<Error> collected = [];
        bool isPersonalData = typeof(IPersonalData).IsAssignableFrom(typeof(T));

        IEnumerable<IValidator<T>> fluentValidators = _serviceProvider.GetServices<IValidator<T>>();
        if (fluentValidators.Any())
        {
            CultureInfo? previousCulture = null;
            CultureInfo? previousUiCulture = null;
            if (_options.Culture is not null)
            {
                previousCulture = CultureInfo.CurrentCulture;
                previousUiCulture = CultureInfo.CurrentUICulture;
                CultureInfo.CurrentCulture = _options.Culture;
                CultureInfo.CurrentUICulture = _options.Culture;
            }

            try
            {
                ValidationContext<T> context = new(instance);
                foreach (IValidator<T> validator in fluentValidators)
                {
                    if (validator is AbstractValidator<T> abstractValidator)
                    {
                        abstractValidator.RuleLevelCascadeMode = _options.DefaultCascadeMode;
                    }

                    ValidationResult result = await validator.ValidateAsync(context, cancellationToken).ConfigureAwait(false);
                    foreach (ValidationFailure failure in result.Errors)
                    {
                        if (failure.Severity == Severity.Info)
                        {
                            continue;
                        }

                        if (failure.Severity == Severity.Warning && !_options.IncludeWarnings)
                        {
                            continue;
                        }

                        collected.Add(MapFailure<T>(failure, isPersonalData));
                    }
                }
            }
            finally
            {
                if (previousCulture is not null && previousUiCulture is not null)
                {
                    CultureInfo.CurrentCulture = previousCulture;
                    CultureInfo.CurrentUICulture = previousUiCulture;
                }
            }
        }

        IEnumerable<IRequestValidator<T>> requestValidators = _serviceProvider.GetServices<IRequestValidator<T>>();
        foreach (IRequestValidator<T> validator in requestValidators)
        {
            IReadOnlyList<Error> errors = await validator.ValidateAsync(instance, cancellationToken).ConfigureAwait(false);
            foreach (Error error in errors)
            {
                collected.Add(error.Type == ErrorType.Validation
                    ? error
                    : error with { Type = ErrorType.Validation });
            }
        }

        return Deduplicate(collected);
    }

    private static Error MapFailure<T>(ValidationFailure failure, bool isPersonalData)
    {
        string code = !string.IsNullOrWhiteSpace(failure.ErrorCode)
            ? failure.ErrorCode
            : !string.IsNullOrWhiteSpace(failure.PropertyName)
                ? $"{typeof(T).Name}.{failure.PropertyName}"
                : ApplicationErrors.ValidationFailed;

        Dictionary<string, object?> metadata = new()
        {
            ["propertyName"] = failure.PropertyName,
            ["severity"] = failure.Severity.ToString(),
        };

        if (!isPersonalData && failure.AttemptedValue is not null)
        {
            metadata["attemptedValue"] = failure.AttemptedValue;
        }

        return Error.Validation(code, failure.ErrorMessage, metadata);
    }

    private static IReadOnlyList<Error> Deduplicate(List<Error> errors)
    {
        if (errors.Count <= 1)
        {
            return errors;
        }

        List<Error> unique = new(errors.Count);
        HashSet<(string Code, string Message, string? PropertyName)> seen = [];

        foreach (Error error in errors)
        {
            string? prop = error.Metadata is not null && error.Metadata.TryGetValue("propertyName", out object? p)
                ? p?.ToString()
                : null;

            if (seen.Add((error.Code, error.Message, prop)))
            {
                unique.Add(error);
            }
        }

        return unique;
    }
}
