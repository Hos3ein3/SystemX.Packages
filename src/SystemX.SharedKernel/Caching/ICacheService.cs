using System;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Caching;

/// <summary>
/// Storage-neutral distributed/in-memory cache contract.
/// </summary>
public interface ICacheService
{
    /// <summary>
    /// Gets a cached value by <paramref name="key"/>, or <see langword="default"/> if not found.
    /// </summary>
    ValueTask<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Stores <paramref name="value"/> under <paramref name="key"/> with optional <paramref name="options"/>.
    /// </summary>
    ValueTask SetAsync<T>(
        string key,
        T value,
        ICacheEntryOptions? options = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes the cached entry for <paramref name="key"/>.
    /// </summary>
    ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Gets an existing cached entry or invokes <paramref name="factory"/> to create and cache it.
    /// </summary>
    ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        ICacheEntryOptions? options = null,
        CancellationToken cancellationToken = default);
}
