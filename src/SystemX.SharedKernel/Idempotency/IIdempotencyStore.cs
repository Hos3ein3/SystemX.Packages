using System;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Idempotency;

/// <summary>
/// Store contract for idempotent command execution. Implemented by the persistence layer.
/// Rules:
/// <list type="bullet">
/// <item><description>Same key + same request hash + <see cref="IdempotencyStatus.Completed"/> returns the saved response.</description></item>
/// <item><description>Same key + different request hash is a <c>Conflict</c>.</description></item>
/// <item><description>Same key while <see cref="IdempotencyStatus.InProgress"/> is a <c>Conflict</c>.</description></item>
/// </list>
/// </summary>
public interface IIdempotencyStore
{
    /// <summary>
    /// Atomically attempts to begin an idempotent operation for <paramref name="key"/>.
    /// Returns <see langword="true"/> if the lock/record was acquired; <see langword="false"/> if a record already exists.
    /// </summary>
    ValueTask<bool> TryBeginAsync(
        string key,
        string requestName,
        string requestHash,
        DateTimeOffset expiresOnUtc,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks the idempotency record as completed (or failed) and stores the serialized response payload.
    /// </summary>
    ValueTask CompleteAsync(
        string key,
        IdempotencyStatus status,
        string? responsePayload,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves an existing idempotency record by <paramref name="key"/>, or <see langword="null"/>.
    /// </summary>
    ValueTask<IIdempotencyRecord?> GetAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>
    /// Removes expired idempotency records as of <paramref name="utcNow"/>.
    /// </summary>
    ValueTask<int> RemoveExpiredAsync(DateTimeOffset utcNow, CancellationToken cancellationToken = default);
}
