using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.Cqrs;

/// <summary>
/// Handles a command of type <typeparamref name="TCommand"/> returning a <see cref="Result"/>.
/// </summary>
/// <typeparam name="TCommand">The command type.</typeparam>
public interface ICommandHandler<in TCommand>
    where TCommand : ICommand
{
    /// <summary>
    /// Handles the specified command.
    /// </summary>
    ValueTask<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default);
}
