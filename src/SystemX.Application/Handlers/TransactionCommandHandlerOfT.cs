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
/// Mode 3 command handler: begins a transaction, runs the handler (which calls <see cref="IUnitOfWork.SaveChangesAsync"/>
/// itself as needed), and commits automatically on success. On failure, disposes without committing.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public abstract class TransactionCommandHandler<TCommand, TResponse> : BaseCommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ITransactionalUnitOfWork _unitOfWork;
    private readonly DomainEventPipeline? _eventPipeline;

    /// <summary>
    /// Initializes a new instance of <see cref="TransactionCommandHandler{TCommand, TResponse}"/>.
    /// </summary>
    protected TransactionCommandHandler(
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

    /// <summary>Gets the transactional unit of work so subclasses can call <see cref="IUnitOfWork.SaveChangesAsync"/>.</summary>
    protected ITransactionalUnitOfWork UnitOfWork => _unitOfWork;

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
