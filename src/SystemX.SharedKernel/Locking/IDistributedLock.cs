using System;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Locking;

/// <summary>
/// Distributed lock contract for coordinating exclusive access across processes.
/// </summary>
public interface IDistributedLock
{
    /// <summary>
    /// Attempts to acquire an exclusive lock for <paramref name="key"/> with the specified <paramref name="expiry"/>.
    /// Returns an <see cref="IAsyncDisposable"/> handle on success, or <see langword="null"/> if the lock is already held.
    /// </summary>
    ValueTask<IAsyncDisposable?> TryAcquireAsync(
        string key,
        TimeSpan expiry,
        CancellationToken cancellationToken = default);
}
