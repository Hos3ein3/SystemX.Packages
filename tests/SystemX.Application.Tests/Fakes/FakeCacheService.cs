using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Caching;

namespace SystemX.Application.Tests.Fakes;

public sealed class FakeCacheService : ICacheService
{
    private readonly ConcurrentDictionary<string, object?> _store = new();

    public ValueTask<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(_store.TryGetValue(key, out object? val) && val is T typed ? typed : default);

    public ValueTask SetAsync<T>(string key, T value, ICacheEntryOptions? options = null, CancellationToken cancellationToken = default)
    {
        _store[key] = value;
        return ValueTask.CompletedTask;
    }

    public ValueTask RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        _store.TryRemove(key, out _);
        return ValueTask.CompletedTask;
    }

    public async ValueTask<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, ValueTask<T>> factory,
        ICacheEntryOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        if (_store.TryGetValue(key, out object? existing) && existing is T typed)
        {
            return typed;
        }

        T created = await factory(cancellationToken).ConfigureAwait(false);
        _store[key] = created;
        return created;
    }
}
