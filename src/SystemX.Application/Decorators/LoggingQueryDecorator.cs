using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Decorators;

/// <summary>
/// Outermost decorator that logs query execution duration and outcome without logging <c>IPersonalData</c> payloads.
/// </summary>
public sealed class LoggingQueryDecorator<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    private readonly IQueryHandler<TQuery, TResponse> _inner;
    private readonly ILogger<LoggingQueryDecorator<TQuery, TResponse>> _logger;

    /// <summary>Initializes a new instance of <see cref="LoggingQueryDecorator{TQuery, TResponse}"/>.</summary>
    public LoggingQueryDecorator(
        IQueryHandler<TQuery, TResponse> inner,
        ILogger<LoggingQueryDecorator<TQuery, TResponse>> logger)
    {
        _inner = Guard.Against.Null(inner);
        _logger = Guard.Against.Null(logger);
    }

    /// <inheritdoc />
    public async ValueTask<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default)
    {
        string name = typeof(TQuery).Name;
        DecoratorHelpers.LogStart(_logger, name, DecoratorHelpers.IsPersonalData<TQuery>());
        long start = Stopwatch.GetTimestamp();

        Result<TResponse> result = await _inner.HandleAsync(query, cancellationToken).ConfigureAwait(false);

        double elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        DecoratorHelpers.LogOutcome(_logger, name, elapsedMs, DecoratorHelpers.FormatOutcome(result));
        return result;
    }
}
