using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SystemX.Application.Context;
using SystemX.Application.Events;
using SystemX.Application.Exceptions;
using AppContext = SystemX.Application.Context.AppContext;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;

namespace SystemX.Application.Handlers;

/// <summary>
/// Mode 1 command handler: begins a transaction, runs the handler, dispatches <c>BeforeCommit</c> events,
/// writes outbox messages, calls <see cref="IUnitOfWork.SaveChangesAsync"/>, commits, and dispatches <c>AfterCommit</c> events.
/// On failure or exception, explicitly rolls back and maps known exceptions via <see cref="IExceptionToErrorMapper"/>.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public abstract class TransactionSaveRollbackCommandHandler<TCommand, TResponse> : BaseCommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ITransactionalUnitOfWork _unitOfWork;
    private readonly IExceptionToErrorMapper _exceptionMapper;
    private readonly DomainEventPipeline? _eventPipeline;

    /// <summary>
    /// Initializes a new instance of <see cref="TransactionSaveRollbackCommandHandler{TCommand, TResponse}"/>.
    /// </summary>
    protected TransactionSaveRollbackCommandHandler(
        ILogger logger,
        IClock clock,
        AppContext appContext,
        ITransactionalUnitOfWork unitOfWork,
        IExceptionToErrorMapper exceptionMapper,
        IServiceProvider? serviceProvider = null)
        : base(logger, clock, appContext)
    {
        _unitOfWork = Guard.Against.Null(unitOfWork);
        _exceptionMapper = Guard.Against.Null(exceptionMapper);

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
            try
            {
                Result<TResponse> result = await ExecuteAsync(command, cancellationToken).ConfigureAwait(false);
                if (result.IsFailure)
                {
                    await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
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
                        await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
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
            catch (OperationCanceledException)
            {
                await transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
                throw;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(CancellationToken.None).ConfigureAwait(false);
                if (_exceptionMapper.TryMap(ex, out Error? error))
                {
                    return error;
                }

                throw;
            }
        }
    }

    /// <summary>
    /// Executes the command business logic inside the active transaction.
    /// </summary>
    protected abstract ValueTask<Result<TResponse>> ExecuteAsync(TCommand command, CancellationToken cancellationToken);
}
