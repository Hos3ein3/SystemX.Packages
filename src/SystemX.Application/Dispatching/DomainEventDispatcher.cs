using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SystemX.Application.Errors;
using SystemX.Application.Options;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Dispatching;

/// <summary>
/// Default <see cref="IDomainEventDispatcher"/> that resolves <see cref="IDomainEventHandler{TEvent}"/>
/// implementations from DI, filters by <see cref="DomainEventTiming"/>, and loops until no new events
/// appear or <see cref="ApplicationOptions.MaxDomainEventDepth"/> is exceeded.
/// </summary>
public sealed class DomainEventDispatcher : IDomainEventDispatcher
{
    private static readonly ConcurrentDictionary<Type, Func<IServiceProvider, IDomainEvent, DomainEventTiming, CancellationToken, ValueTask>> Invokers = new();

    private readonly IServiceProvider _serviceProvider;
    private readonly int _maxDepth;

    /// <summary>
    /// Initializes a new instance of <see cref="DomainEventDispatcher"/>.
    /// </summary>
    public DomainEventDispatcher(
        IServiceProvider serviceProvider,
        IOptions<ApplicationOptions>? options = null)
    {
        _serviceProvider = Guard.Against.Null(serviceProvider);
        _maxDepth = options?.Value.MaxDomainEventDepth ?? 10;
        Guard.Against.NegativeOrZero(_maxDepth);
    }

    /// <inheritdoc />
    public async ValueTask DispatchAsync(
        IEnumerable<IDomainEvent> domainEvents,
        DomainEventTiming timing,
        CancellationToken cancellationToken = default)
    {
        Guard.Against.Null(domainEvents);

        IDomainEventCollector? collector = _serviceProvider.GetService<IDomainEventCollector>();
        HashSet<Guid> dispatchedIds = [];
        List<IDomainEvent> pending = domainEvents.ToList();

        int depth = 0;
        while (pending.Count > 0)
        {
            cancellationToken.ThrowIfCancellationRequested();

            depth++;
            if (depth > _maxDepth)
            {
                Error error = ApplicationErrors.MaxDomainEventDepth(_maxDepth);
                throw new BaseDomainException(error.Message, error.Code);
            }

            foreach (IDomainEvent domainEvent in pending)
            {
                dispatchedIds.Add(domainEvent.EventId);
                Func<IServiceProvider, IDomainEvent, DomainEventTiming, CancellationToken, ValueTask> invoker =
                    Invokers.GetOrAdd(domainEvent.GetType(), CreateInvoker);

                await invoker(_serviceProvider, domainEvent, timing, cancellationToken).ConfigureAwait(false);
            }

            pending.Clear();
            if (timing == DomainEventTiming.BeforeCommit && collector is not null)
            {
                foreach (IDomainEvent collected in collector.Collect())
                {
                    if (!dispatchedIds.Contains(collected.EventId))
                    {
                        pending.Add(collected);
                    }
                }
            }
        }
    }

    private static Func<IServiceProvider, IDomainEvent, DomainEventTiming, CancellationToken, ValueTask> CreateInvoker(Type eventType)
    {
        MethodInfo method = typeof(DomainEventDispatcher)
            .GetMethod(nameof(DispatchTypedAsync), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(eventType);

        return (Func<IServiceProvider, IDomainEvent, DomainEventTiming, CancellationToken, ValueTask>)method.CreateDelegate(
            typeof(Func<IServiceProvider, IDomainEvent, DomainEventTiming, CancellationToken, ValueTask>));
    }

    private static async ValueTask DispatchTypedAsync<TEvent>(
        IServiceProvider serviceProvider,
        IDomainEvent domainEvent,
        DomainEventTiming timing,
        CancellationToken cancellationToken)
        where TEvent : IDomainEvent
    {
        IEnumerable<IDomainEventHandler<TEvent>> handlers =
            serviceProvider.GetServices<IDomainEventHandler<TEvent>>();

        TEvent typedEvent = (TEvent)domainEvent;
        foreach (IDomainEventHandler<TEvent> handler in handlers)
        {
            if (handler.Timing == timing)
            {
                await handler.HandleAsync(typedEvent, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
