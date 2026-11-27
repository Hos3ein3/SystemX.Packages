using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Dispatching;

/// <summary>
/// Dispatches CQRS queries to their registered <see cref="IQueryHandler{TQuery, TResponse}"/> in DI.
/// </summary>
public interface IQueryDispatcher
{
    /// <summary>
    /// Dispatches a query and returns its <see cref="Result{TResponse}"/>.
    /// </summary>
    ValueTask<Result<TResponse>> DispatchAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResponse>;
}
