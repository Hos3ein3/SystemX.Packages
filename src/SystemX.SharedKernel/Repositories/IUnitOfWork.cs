using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Repositories;

/// <summary>
/// Coordinates persistence of pending changes across repositories.
/// Commit semantics (transactional vs. single-document) depend on the underlying persistence store.
/// </summary>
public interface IUnitOfWork
{
    /// <summary>
    /// Persists all pending changes to the underlying store.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The number of state entries written to the store.</returns>
    ValueTask<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
