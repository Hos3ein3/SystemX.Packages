using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.Cqrs;

/// <summary>
/// Validates a request of type <typeparamref name="TRequest"/> and returns any validation <see cref="Error"/> instances.
/// Validation failures are converted to a <see cref="Result"/> failure with <see cref="ErrorType.Validation"/> rather than throwing exceptions.
/// </summary>
/// <typeparam name="TRequest">The request type to validate.</typeparam>
public interface IRequestValidator<in TRequest>
{
    /// <summary>
    /// Validates <paramref name="request"/> asynchronously.
    /// </summary>
    ValueTask<IReadOnlyList<Error>> ValidateAsync(TRequest request, CancellationToken cancellationToken = default);
}
