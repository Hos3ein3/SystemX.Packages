using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Dispatching;

/// <summary>
/// Dispatches CQRS commands to their registered <see cref="ICommandHandler{TCommand}"/>
/// or <see cref="ICommandHandler{TCommand, TResponse}"/> in DI.
/// </summary>
public interface ICommandDispatcher
{
    /// <summary>
    /// Dispatches a command that does not return a value.
    /// </summary>
    ValueTask<Result> DispatchAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand;

    /// <summary>
    /// Dispatches a command that returns a <typeparamref name="TResponse"/> value.
    /// </summary>
    ValueTask<Result<TResponse>> DispatchAsync<TCommand, TResponse>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : ICommand<TResponse>;
}
