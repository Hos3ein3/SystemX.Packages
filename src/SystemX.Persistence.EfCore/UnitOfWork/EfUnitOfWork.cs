using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SystemX.SharedKernel.Repositories;

namespace SystemX.Persistence.EfCore.UnitOfWork;

/// <summary>
/// EF Core implementation of <see cref="ITransactionalUnitOfWork"/>.
/// Fails clearly if <see cref="BeginTransactionAsync"/> is called while a transaction is already active.
/// </summary>
public sealed class EfUnitOfWork : ITransactionalUnitOfWork
{
    private readonly DbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of <see cref="EfUnitOfWork"/>.
    /// </summary>
    public EfUnitOfWork(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <inheritdoc />
    public async ValueTask<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public async ValueTask<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_dbContext.Database.CurrentTransaction is not null)
        {
            throw new InvalidOperationException(
                "A database transaction is already active on this DbContext. Nested transactions are not supported.");
        }

        IDbContextTransaction transaction = await _dbContext.Database
            .BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);

        return new EfUnitOfWorkTransaction(transaction);
    }

    /// <summary>
    /// Executes <paramref name="operation"/> inside the EF Core <see cref="IExecutionStrategy"/>
    /// (required by providers such as SQL Server or PostgreSQL when retry-on-failure is enabled).
    /// </summary>
    public Task ExecuteInStrategyAsync(
        Func<CancellationToken, Task> operation,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(operation);
        IExecutionStrategy strategy = _dbContext.Database.CreateExecutionStrategy();
        return strategy.ExecuteAsync(operation, cancellationToken);
    }
}
