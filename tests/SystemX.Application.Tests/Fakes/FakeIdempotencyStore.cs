using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Idempotency;

namespace SystemX.Application.Tests.Fakes;

public sealed class FakeIdempotencyStore : IIdempotencyStore
{
    private readonly ConcurrentDictionary<string, Record> _records = new();

    public ValueTask<bool> TryBeginAsync(
        string key,
        string requestName,
        string requestHash,
        DateTimeOffset expiresOnUtc,
        CancellationToken cancellationToken = default)
    {
        Record record = new(key, requestName, requestHash, IdempotencyStatus.InProgress, null, expiresOnUtc, expiresOnUtc);
        return ValueTask.FromResult(_records.TryAdd(key, record));
    }

    public ValueTask CompleteAsync(
        string key,
        IdempotencyStatus status,
        string? responsePayload,
        CancellationToken cancellationToken = default)
    {
        if (_records.TryGetValue(key, out Record? existing))
        {
            _records[key] = existing with { Status = status, ResponsePayload = responsePayload };
        }

        return ValueTask.CompletedTask;
    }

    public ValueTask<IIdempotencyRecord?> GetAsync(string key, CancellationToken cancellationToken = default)
        => ValueTask.FromResult<IIdempotencyRecord?>(_records.TryGetValue(key, out Record? rec) ? rec : null);

    public ValueTask<int> RemoveExpiredAsync(DateTimeOffset utcNow, CancellationToken cancellationToken = default)
        => ValueTask.FromResult(0);

    public void Seed(string key, string requestName, string requestHash, IdempotencyStatus status, string? payload = null)
        => _records[key] = new Record(key, requestName, requestHash, status, payload, DateTimeOffset.MinValue, DateTimeOffset.MaxValue);

    private sealed record Record(
        string Key,
        string RequestName,
        string RequestHash,
        IdempotencyStatus Status,
        string? ResponsePayload,
        DateTimeOffset CreatedOnUtc,
        DateTimeOffset ExpiresOnUtc) : IIdempotencyRecord;
}
