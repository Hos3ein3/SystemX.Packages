using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Tenancy;

namespace SystemX.Application.Decorators;

/// <summary>
/// Decorator that creates an <see cref="Activity"/> and records handler count/duration metrics.
/// </summary>
public sealed class TelemetryCommandDecorator<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ICommandHandler<TCommand, TResponse> _inner;
    private readonly ITenantProvider _tenantProvider;
    private readonly ICorrelationContext _correlationContext;

    /// <summary>Initializes a new instance of <see cref="TelemetryCommandDecorator{TCommand, TResponse}"/>.</summary>
    public TelemetryCommandDecorator(
        ICommandHandler<TCommand, TResponse> inner,
        ITenantProvider tenantProvider,
        ICorrelationContext correlationContext)
    {
        _inner = Guard.Against.Null(inner);
        _tenantProvider = Guard.Against.Null(tenantProvider);
        _correlationContext = Guard.Against.Null(correlationContext);
    }

    /// <inheritdoc />
    public async ValueTask<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        string name = typeof(TCommand).Name;
        using Activity? activity = DecoratorHelpers.StartActivity(name, _tenantProvider, _correlationContext);
        long start = Stopwatch.GetTimestamp();

        Result<TResponse> result = await _inner.HandleAsync(command, cancellationToken).ConfigureAwait(false);

        double elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
        DecoratorHelpers.RecordMetrics(name, result.IsSuccess, elapsedMs);
        activity?.SetStatus(result.IsSuccess ? ActivityStatusCode.Ok : ActivityStatusCode.Error);
        return result;
    }
}
