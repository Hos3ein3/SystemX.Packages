using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.Cqrs;

/// <summary>
/// Handles a command of type <typeparamref name="TCommand"/> returning a <see cref="Result{TResponse}"/>.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    /// <summary>
    /// Handles the specified command.
    /// </summary>
    ValueTask<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
