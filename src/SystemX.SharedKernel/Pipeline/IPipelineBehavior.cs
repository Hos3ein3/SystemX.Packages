using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Pipeline;

/// <summary>
/// Pipeline behavior wrapping a CQRS request handler.
/// </summary>
/// <typeparam name="TRequest">The request type.</typeparam>
/// <typeparam name="TResponse">The response type.</typeparam>
public interface IPipelineBehavior<in TRequest, TResponse>
{
    /// <summary>
    /// Gets the execution order of this behavior (lower values execute earlier in the pipeline).
    /// </summary>
    int Order { get; }

    /// <summary>
    /// Handles the request and invokes <paramref name="next"/> to continue the pipeline.
    /// </summary>
    ValueTask<TResponse> HandleAsync(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken = default);
}
