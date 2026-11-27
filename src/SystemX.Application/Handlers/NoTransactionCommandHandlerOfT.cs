using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.Application.Context;
using SystemX.Application.Exceptions;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;
using AppContext = SystemX.Application.Context.AppContext;

namespace SystemX.Application.Handlers;

/// <summary>
/// Mode 4 command handler: no transaction and no automatic save.
/// Converts <see cref="BaseDomainException"/> to a <see cref="Result{TResponse}"/> failure.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public abstract class NoTransactionCommandHandler<TCommand, TResponse> : BaseCommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private static readonly DomainExceptionMapper DomainMapper = new();

    /// <summary>
    /// Initializes a new instance of <see cref="NoTransactionCommandHandler{TCommand, TResponse}"/>.
    /// </summary>
    protected NoTransactionCommandHandler(ILogger logger, IClock clock, AppContext appContext)
        : base(logger, clock, appContext)
    {
    }

    /// <inheritdoc />
    public sealed override async ValueTask<Result<TResponse>> HandleAsync(
        TCommand command,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(command);

        try
        {
            return await ExecuteAsync(command, cancellationToken).ConfigureAwait(false);
        }
        catch (BaseDomainException ex) when (DomainMapper.TryMap(ex, out Error? error))
        {
            return error;
        }
    }

    /// <summary>
    /// Executes the command logic without a managed transaction.
    /// </summary>
    protected abstract ValueTask<Result<TResponse>> ExecuteAsync(TCommand command, CancellationToken cancellationToken);
}
