using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Dispatching;

/// <summary>
/// Default <see cref="ICommandDispatcher"/> resolving handlers from <see cref="IServiceProvider"/>
/// with cached handler-invocation delegates.
/// </summary>
public sealed class CommandDispatcher : ICommandDispatcher
{
    private static readonly ConcurrentDictionary<Type, Func<IServiceProvider, object, CancellationToken, ValueTask<Result>>> VoidHandlers = new();
    private static readonly ConcurrentDictionary<(Type, Type), Delegate> TypedHandlers = new();

    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Initializes a new instance of <see cref="CommandDispatcher"/>.
    /// </summary>
    public CommandDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = Guard.Against.Null(serviceProvider);
    }

    /// <inheritdoc />
    public ValueTask<Result> DispatchAsync<TCommand>(TCommand command, CancellationToken cancellationToken = default)
        where TCommand : ICommand
    {
        ArgumentNullException.ThrowIfNull(command);

        Func<IServiceProvider, object, CancellationToken, ValueTask<Result>> invoker = VoidHandlers.GetOrAdd(
            typeof(TCommand),
            static _ => static (sp, cmd, ct) =>
            {
                ICommandHandler<TCommand> handler = sp.GetRequiredService<ICommandHandler<TCommand>>();
                return handler.HandleAsync((TCommand)cmd, ct);
            });

        return invoker(_serviceProvider, command, cancellationToken);
    }

    /// <inheritdoc />
    public ValueTask<Result<TResponse>> DispatchAsync<TCommand, TResponse>(
        TCommand command,
        CancellationToken cancellationToken = default)
        where TCommand : ICommand<TResponse>
    {
        ArgumentNullException.ThrowIfNull(command);

        Func<IServiceProvider, TCommand, CancellationToken, ValueTask<Result<TResponse>>> invoker =
            (Func<IServiceProvider, TCommand, CancellationToken, ValueTask<Result<TResponse>>>)TypedHandlers.GetOrAdd(
                (typeof(TCommand), typeof(TResponse)),
                static _ => new Func<IServiceProvider, TCommand, CancellationToken, ValueTask<Result<TResponse>>>(
                    static (sp, cmd, ct) =>
                    {
                        ICommandHandler<TCommand, TResponse> handler =
                            sp.GetRequiredService<ICommandHandler<TCommand, TResponse>>();
                        return handler.HandleAsync(cmd, ct);
                    }));

        return invoker(_serviceProvider, command, cancellationToken);
    }
}
