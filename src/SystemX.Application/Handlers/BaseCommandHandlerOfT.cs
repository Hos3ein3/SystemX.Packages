using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.Application.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;

namespace SystemX.Application.Handlers;

/// <summary>
/// Abstract root base class for command handlers returning a <see cref="Result{TResponse}"/>.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public abstract class BaseCommandHandler<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    /// <summary>
    /// Initializes a new instance of <see cref="BaseCommandHandler{TCommand, TResponse}"/>.
    /// </summary>
    protected BaseCommandHandler(ILogger logger, IClock clock, AppContext appContext)
    {
        Logger = Guard.Against.Null(logger);
        Clock = Guard.Against.Null(clock);
        AppContext = Guard.Against.Null(appContext);
    }

    /// <summary>Gets the logger for this handler.</summary>
    protected ILogger Logger { get; }

    /// <summary>Gets the clock abstraction.</summary>
    protected IClock Clock { get; }

    /// <summary>Gets the ambient application execution context.</summary>
    protected AppContext AppContext { get; }

    /// <inheritdoc />
    public abstract ValueTask<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
