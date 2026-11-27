using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Dispatching;

/// <summary>
/// Default <see cref="IQueryDispatcher"/> resolving handlers from <see cref="IServiceProvider"/>
/// with cached handler-invocation delegates.
/// </summary>
public sealed class QueryDispatcher : IQueryDispatcher
{
    private static readonly ConcurrentDictionary<(Type, Type), Delegate> TypedHandlers = new();

    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Initializes a new instance of <see cref="QueryDispatcher"/>.
    /// </summary>
    public QueryDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = Guard.Against.Null(serviceProvider);
    }

    /// <inheritdoc />
    public ValueTask<Result<TResponse>> DispatchAsync<TQuery, TResponse>(
        TQuery query,
        CancellationToken cancellationToken = default)
        where TQuery : IQuery<TResponse>
    {
        ArgumentNullException.ThrowIfNull(query);

        Func<IServiceProvider, TQuery, CancellationToken, ValueTask<Result<TResponse>>> invoker =
            (Func<IServiceProvider, TQuery, CancellationToken, ValueTask<Result<TResponse>>>)TypedHandlers.GetOrAdd(
                (typeof(TQuery), typeof(TResponse)),
                static _ => new Func<IServiceProvider, TQuery, CancellationToken, ValueTask<Result<TResponse>>>(
                    static (sp, q, ct) =>
                    {
                        IQueryHandler<TQuery, TResponse> handler =
                            sp.GetRequiredService<IQueryHandler<TQuery, TResponse>>();
                        return handler.HandleAsync(q, ct);
                    }));

        return invoker(_serviceProvider, query, cancellationToken);
    }
}
