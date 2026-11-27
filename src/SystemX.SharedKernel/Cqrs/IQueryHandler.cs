using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.Cqrs;

/// <summary>
/// Handles a query of type <typeparamref name="TQuery"/> returning a <see cref="Result{TResponse}"/>.
/// </summary>
/// <typeparam name="TQuery">The query type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    /// <summary>
    /// Handles the specified query.
    /// </summary>
    ValueTask<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);
}
