using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Repositories;

/// <summary>
/// Extends <see cref="IUnitOfWork"/> with explicit transaction management.
/// <see cref="IUnitOfWork"/> stays small; stores without transactions implement only <see cref="IUnitOfWork"/>.
/// Implemented by the persistence layer.
/// </summary>
public interface ITransactionalUnitOfWork : IUnitOfWork
{
    /// <summary>
    /// Begins a new persistence transaction.
    /// </summary>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>An <see cref="IUnitOfWorkTransaction"/> representing the active transaction.</returns>
    ValueTask<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
