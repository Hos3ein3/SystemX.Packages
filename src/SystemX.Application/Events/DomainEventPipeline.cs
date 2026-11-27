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
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;

namespace SystemX.Application.Events;

internal sealed class DomainEventPipeline
{
    private static readonly ConcurrentDictionary<Type, Func<IServiceProvider, IDomainEvent, IEnumerable<IIntegrationEvent>>> MapperInvokers = new();

    private readonly IServiceProvider _serviceProvider;
    private readonly IDomainEventDispatcher _domainEventDispatcher;
    private readonly int _maxDepth;

    public DomainEventPipeline(
        IServiceProvider serviceProvider,
        IDomainEventDispatcher domainEventDispatcher,
        IOptions<ApplicationOptions>? options = null)
    {
        _serviceProvider = Guard.Against.Null(serviceProvider);
        _domainEventDispatcher = Guard.Against.Null(domainEventDispatcher);
        _maxDepth = options?.Value.MaxDomainEventDepth ?? 10;
    }

    public async ValueTask<Result<IReadOnlyList<IDomainEvent>>> ExecuteBeforeCommitAsync(CancellationToken cancellationToken)
    {
        IDomainEventCollector? collector = _serviceProvider.GetService<IDomainEventCollector>();
        if (collector is null)
        {
            return Array.Empty<IDomainEvent>();
        }

        List<IDomainEvent> allCollected = [];
        HashSet<Guid> processedIds = [];
        int depth = 0;

        while (true)
        {
            cancellationToken.ThrowIfCancellationRequested();

            List<IDomainEvent> batch = collector.Collect()
                .Where(e => processedIds.Add(e.EventId))
                .ToList();

            if (batch.Count == 0)
            {
                break;
            }

            depth++;
            if (depth > _maxDepth)
            {
                return ApplicationErrors.MaxDomainEventDepth(_maxDepth);
            }

            allCollected.AddRange(batch);
            await _domainEventDispatcher
                .DispatchAsync(batch, DomainEventTiming.BeforeCommit, cancellationToken)
                .ConfigureAwait(false);
        }

        if (allCollected.Count > 0)
        {
            await WriteOutboxMessagesAsync(allCollected, cancellationToken).ConfigureAwait(false);
        }

        return allCollected;
    }

    public async ValueTask ExecuteAfterCommitAsync(
        IReadOnlyList<IDomainEvent> collectedEvents,
        CancellationToken cancellationToken)
    {
        if (collectedEvents.Count > 0)
        {
            await _domainEventDispatcher
                .DispatchAsync(collectedEvents, DomainEventTiming.AfterCommit, cancellationToken)
                .ConfigureAwait(false);
        }

        IDomainEventCollector? collector = _serviceProvider.GetService<IDomainEventCollector>();
        collector?.Clear();
    }

    private async ValueTask WriteOutboxMessagesAsync(
        IReadOnlyList<IDomainEvent> domainEvents,
        CancellationToken cancellationToken)
    {
        IOutboxStore? outboxStore = _serviceProvider.GetService<IOutboxStore>();
        IMessageSerializer? serializer = _serviceProvider.GetService<IMessageSerializer>();
        if (outboxStore is null || serializer is null)
        {
            return;
        }

        ICorrelationContext? correlation = _serviceProvider.GetService<ICorrelationContext>();
        ITenantProvider? tenantProvider = _serviceProvider.GetService<ITenantProvider>();
        string? tenantId = tenantProvider?.HasTenant == true ? tenantProvider.Current?.Id.Value : null;

        foreach (IDomainEvent domainEvent in domainEvents)
        {
            Func<IServiceProvider, IDomainEvent, IEnumerable<IIntegrationEvent>> mapInvoker =
                MapperInvokers.GetOrAdd(domainEvent.GetType(), CreateMapInvoker);

            foreach (IIntegrationEvent integrationEvent in mapInvoker(_serviceProvider, domainEvent))
            {
                string payload = serializer.Serialize(integrationEvent);
                OutboxMessageRecord message = new(
                    Id: IdGenerator.NewGuid(),
                    Type: integrationEvent.GetType().FullName ?? integrationEvent.GetType().Name,
                    Payload: payload,
                    OccurredOnUtc: integrationEvent.OccurredOnUtc,
                    ProcessedOnUtc: null,
                    RetryCount: 0,
                    Error: null,
                    Status: OutboxStatus.Pending,
                    CorrelationId: integrationEvent.CorrelationId ?? correlation?.CorrelationId,
                    CausationId: integrationEvent.CausationId ?? correlation?.CausationId,
                    TraceId: integrationEvent.TraceId ?? correlation?.TraceId,
                    TenantId: integrationEvent.TenantId ?? tenantId,
                    EventVersion: integrationEvent.EventVersion,
                    NextAttemptOnUtc: null,
                    ConcurrencyToken: IdGenerator.NewStringId());

                await outboxStore.AddAsync(message, cancellationToken).ConfigureAwait(false);
            }
        }
    }

    private static Func<IServiceProvider, IDomainEvent, IEnumerable<IIntegrationEvent>> CreateMapInvoker(Type eventType)
    {
        MethodInfo method = typeof(DomainEventPipeline)
            .GetMethod(nameof(MapTyped), BindingFlags.NonPublic | BindingFlags.Static)!
            .MakeGenericMethod(eventType);

        return (Func<IServiceProvider, IDomainEvent, IEnumerable<IIntegrationEvent>>)method.CreateDelegate(
            typeof(Func<IServiceProvider, IDomainEvent, IEnumerable<IIntegrationEvent>>));
    }

    private static IEnumerable<IIntegrationEvent> MapTyped<TEvent>(
        IServiceProvider serviceProvider,
        IDomainEvent domainEvent)
        where TEvent : IDomainEvent
    {
        IEnumerable<IIntegrationEventMapper<TEvent>> mappers =
            serviceProvider.GetServices<IIntegrationEventMapper<TEvent>>();

        TEvent typed = (TEvent)domainEvent;
        foreach (IIntegrationEventMapper<TEvent> mapper in mappers)
        {
            foreach (IIntegrationEvent integrationEvent in mapper.Map(typed))
            {
                yield return integrationEvent;
            }
        }
    }

    private sealed record OutboxMessageRecord(
        Guid Id,
        string Type,
        string Payload,
        DateTimeOffset OccurredOnUtc,
        DateTimeOffset? ProcessedOnUtc,
        int RetryCount,
        string? Error,
        OutboxStatus Status,
        string? CorrelationId,
        string? CausationId,
        string? TraceId,
        string? TenantId,
        int EventVersion,
        DateTimeOffset? NextAttemptOnUtc,
        string ConcurrencyToken) : IOutboxMessage;
}
