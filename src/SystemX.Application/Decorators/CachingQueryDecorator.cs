using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Caching;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Pipeline;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Decorators;

/// <summary>
/// Decorator that caches successful query results for queries implementing <see cref="ICachedQuery"/>.
/// </summary>
public sealed class CachingQueryDecorator<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    private readonly IQueryHandler<TQuery, TResponse> _inner;
    private readonly ICacheService _cacheService;

    /// <summary>Initializes a new instance of <see cref="CachingQueryDecorator{TQuery, TResponse}"/>.</summary>
    public CachingQueryDecorator(IQueryHandler<TQuery, TResponse> inner, ICacheService cacheService)
    {
        _inner = Guard.Against.Null(inner);
        _cacheService = Guard.Against.Null(cacheService);
    }

    /// <inheritdoc />
    public async ValueTask<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default)
    {
        if (query is not ICachedQuery cachedQuery)
        {
            return await _inner.HandleAsync(query, cancellationToken).ConfigureAwait(false);
        }

        CacheEntry? hit = await _cacheService
            .GetAsync<CacheEntry>(cachedQuery.CacheKey, cancellationToken)
            .ConfigureAwait(false);

        if (hit is not null)
        {
            return hit.Value;
        }

        Result<TResponse> result = await _inner.HandleAsync(query, cancellationToken).ConfigureAwait(false);
        if (result.TryGetValue(out TResponse? value))
        {
            CacheOptions options = new(cachedQuery.Duration);
            await _cacheService
                .SetAsync(cachedQuery.CacheKey, new CacheEntry(value), options, cancellationToken)
                .ConfigureAwait(false);
        }

        return result;
    }

    private sealed record CacheEntry(TResponse Value);

    private sealed class CacheOptions(TimeSpan? absolute) : ICacheEntryOptions
    {
        public TimeSpan? AbsoluteExpirationRelativeToNow { get; } = absolute;
        public TimeSpan? SlidingExpiration => null;
        public IReadOnlyCollection<string> Tags { get; } = Array.Empty<string>();
    }
}
