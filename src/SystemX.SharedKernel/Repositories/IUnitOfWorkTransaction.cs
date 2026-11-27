using System;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Repositories;

/// <summary>
/// Represents an active unit-of-work transaction supporting explicit commit and rollback.
/// Implemented by the persistence layer.
/// </summary>
public interface IUnitOfWorkTransaction : IAsyncDisposable
{
    /// <summary>
    /// Gets a value indicating whether the transaction has already been committed or rolled back.
    /// </summary>
    bool IsCompleted { get; }

    /// <summary>
    /// Commits all changes made within this transaction.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    ValueTask CommitAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Rolls back all changes made within this transaction.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    ValueTask RollbackAsync(CancellationToken cancellationToken = default);
}
