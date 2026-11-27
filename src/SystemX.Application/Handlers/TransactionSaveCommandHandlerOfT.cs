using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SystemX.Application.Context;
using SystemX.Application.Events;
using AppContext = SystemX.Application.Context.AppContext;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;

namespace SystemX.Application.Handlers;

/// <summary>
/// Mode 2 command handler: begins a transaction, runs the handler, dispatches domain events / outbox,
/// calls <see cref="IUnitOfWork.SaveChangesAsync"/>, and commits.
/// On failure, skips save and commit and disposes the transaction (no explicit rollback). Exceptions propagate.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public abstract class TransactionSaveCommandHandler<TCommand, TResponse> : BaseCommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ITransactionalUnitOfWork _unitOfWork;
    private readonly DomainEventPipeline? _eventPipeline;

    /// <summary>
    /// Initializes a new instance of <see cref="TransactionSaveCommandHandler{TCommand, TResponse}"/>.
    /// </summary>
    protected TransactionSaveCommandHandler(
        ILogger logger,
        IClock clock,
        AppContext appContext,
        ITransactionalUnitOfWork unitOfWork,
        IServiceProvider? serviceProvider = null)
        : base(logger, clock, appContext)
    {
        _unitOfWork = Guard.Against.Null(unitOfWork);

        IDomainEventDispatcher? dispatcher = serviceProvider?.GetService<IDomainEventDispatcher>();
        if (serviceProvider is not null && dispatcher is not null)
        {
            _eventPipeline = new DomainEventPipeline(serviceProvider, dispatcher);
        }
    }

    /// <inheritdoc />
    public sealed override async ValueTask<Result<TResponse>> HandleAsync(
        TCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        IUnitOfWorkTransaction transaction = await _unitOfWork
            .BeginTransactionAsync(cancellationToken)
            .ConfigureAwait(false);

        await using (transaction.ConfigureAwait(false))
        {
            Result<TResponse> result = await ExecuteAsync(command, cancellationToken).ConfigureAwait(false);
            if (result.IsFailure)
            {
                return result;
            }

            IReadOnlyList<IDomainEvent> collected = [];
            if (_eventPipeline is not null)
            {
                Result<IReadOnlyList<IDomainEvent>> beforeResult = await _eventPipeline
                    .ExecuteBeforeCommitAsync(cancellationToken)
                    .ConfigureAwait(false);

                if (beforeResult.IsFailure)
                {
                    return Result<TResponse>.Fail(beforeResult.GetErrors());
                }

                collected = beforeResult.ValueOrThrow();
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);

            if (_eventPipeline is not null)
            {
                await _eventPipeline.ExecuteAfterCommitAsync(collected, cancellationToken).ConfigureAwait(false);
            }

            return result;
        }
    }

    /// <summary>
    /// Executes the command business logic inside the active transaction.
    /// </summary>
    protected abstract ValueTask<Result<TResponse>> ExecuteAsync(TCommand command, CancellationToken cancellationToken);
}
