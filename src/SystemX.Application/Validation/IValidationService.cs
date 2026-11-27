using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Validation;

/// <summary>
/// Runs all registered FluentValidation <c>IValidator&lt;T&gt;</c> and SharedKernel
/// <c>IRequestValidator&lt;T&gt;</c> instances for a given request or model.
/// </summary>
public interface IValidationService
{
    /// <summary>
    /// Validates <paramref name="instance"/> and returns a <see cref="Result"/>
    /// (failing with <see cref="ErrorType.Validation"/> errors if invalid).
    /// </summary>
    ValueTask<Result> ValidateAsync<T>(T instance, CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates <paramref name="instance"/> and returns the deduplicated list of validation errors.
    /// </summary>
    ValueTask<IReadOnlyList<Error>> GetErrorsAsync<T>(T instance, CancellationToken cancellationToken = default);
}
