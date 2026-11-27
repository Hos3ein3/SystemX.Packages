using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Repositories;

namespace SystemX.Application.Tests.Fakes;

public sealed class FakeTransactionalUnitOfWork : ITransactionalUnitOfWork
{
    public List<string> Calls { get; } = [];
    public int SaveChangesCount { get; private set; }
    public FakeTransaction? LastTransaction { get; private set; }
    public Exception? ThrowOnSaveChanges { get; set; }

    public ValueTask<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Calls.Add("BeginTransaction");
        LastTransaction = new FakeTransaction(Calls);
        return ValueTask.FromResult<IUnitOfWorkTransaction>(LastTransaction);
    }

    public ValueTask<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Calls.Add("SaveChanges");
        if (ThrowOnSaveChanges is not null)
        {
            throw ThrowOnSaveChanges;
        }

        SaveChangesCount++;
        return ValueTask.FromResult(1);
    }

    public sealed class FakeTransaction(List<string> calls) : IUnitOfWorkTransaction
    {
        public bool IsCompleted { get; private set; }
        public bool IsDisposed { get; private set; }

        public ValueTask CommitAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            calls.Add("Commit");
            IsCompleted = true;
            return ValueTask.CompletedTask;
        }

        public ValueTask RollbackAsync(CancellationToken cancellationToken = default)
        {
            calls.Add("Rollback");
            IsCompleted = true;
            return ValueTask.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            calls.Add("Dispose");
            IsDisposed = true;
            return ValueTask.CompletedTask;
        }
    }
}
