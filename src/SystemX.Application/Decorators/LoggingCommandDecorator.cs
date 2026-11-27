using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Decorators;

/// <summary>
/// Outermost decorator that logs command execution duration and outcome without logging <c>IPersonalData</c> payloads.
/// </summary>
public sealed class LoggingCommandDecorator<TCommand> : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    private readonly ICommandHandler<TCommand> _inner;
    private readonly ILogger<LoggingCommandDecorator<TCommand>> _logger;

    /// <summary>Initializes a new instance of <see cref="LoggingCommandDecorator{TCommand}"/>.</summary>
    public LoggingCommandDecorator(
        ICommandHandler<TCommand> inner,
        ILogger<LoggingCommandDecorator<TCommand>> logger)
    {
        _inner = Guard.Against.Null(inner);
        _logger = Guard.Against.Null(logger);
    }

    /// <inheritdoc />
    public async ValueTask<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        string name = typeof(TCommand).Name;
        DecoratorHelpers.LogStart(_logger, name, DecoratorHelpers.IsPersonalData<TCommand>());
        long start = Stopwatch.GetTimestamp();

        Result result = await _inner.HandleAsync(command, cancellationToken).ConfigureAwait(false);

        double elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        DecoratorHelpers.LogOutcome(_logger, name, elapsedMs, DecoratorHelpers.FormatOutcome(result));
        return result;
    }
}
