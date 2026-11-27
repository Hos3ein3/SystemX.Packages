using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Application.Dispatching;
using SystemX.Application.Options;
using SystemX.Application.Tests.Fakes;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.Application.Tests.Dispatching;

public sealed class DomainEventDispatcherTests
{
    private sealed record TestEvent(int Step) : BaseDomainEvent(FixedClockInstance);
    private static readonly FixedClock FixedClockInstance = new();

    private sealed class BeforeHandler(List<string> log, FakeDomainEventCollector? collector = null, int maxEmit = 0)
        : IDomainEventHandler<TestEvent>
    {
        public DomainEventTiming Timing => DomainEventTiming.BeforeCommit;

        public ValueTask HandleAsync(TestEvent domainEvent, CancellationToken cancellationToken = default)
        {
            log.Add($"Before:{domainEvent.Step}");
            if (collector is not null && domainEvent.Step < maxEmit)
            {
                collector.Add(new TestEvent(domainEvent.Step + 1));
            }

            return ValueTask.CompletedTask;
        }
    }

    private sealed class AfterHandler(List<string> log) : IDomainEventHandler<TestEvent>
    {
        public DomainEventTiming Timing => DomainEventTiming.AfterCommit;

        public ValueTask HandleAsync(TestEvent domainEvent, CancellationToken cancellationToken = default)
        {
            log.Add($"After:{domainEvent.Step}");
            return ValueTask.CompletedTask;
        }
    }

    [Fact]
    public async Task DispatchAsync_FiltersByTiming_AndEnforcesMaxDepth()
    {
        List<string> log = [];
        FakeDomainEventCollector collector = new();
        ServiceCollection services = new();
        services.Configure<ApplicationOptions>(o => o.MaxDomainEventDepth = 2);
        services.AddSingleton<IDomainEventCollector>(collector);
        services.AddSingleton<IDomainEventHandler<TestEvent>>(new BeforeHandler(log, collector, maxEmit: 5));
        services.AddSingleton<IDomainEventHandler<TestEvent>>(new AfterHandler(log));

        using ServiceProvider sp = services.BuildServiceProvider();
        DomainEventDispatcher dispatcher = new(
            sp,
            sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApplicationOptions>>());

        BaseDomainException ex = await Assert.ThrowsAsync<BaseDomainException>(() =>
            dispatcher.DispatchAsync([new TestEvent(1)], DomainEventTiming.BeforeCommit).AsTask());

        Assert.Equal("Application.DomainEventDepthExceeded", ex.Code);
        Assert.Equal(["Before:1", "Before:2"], log);
    }

    [Fact]
    public async Task DispatchAsync_AfterCommit_RunsOnlyAfterCommitHandlers()
    {
        List<string> log = [];
        ServiceCollection services = new();
        services.AddSingleton<IDomainEventHandler<TestEvent>>(new BeforeHandler(log));
        services.AddSingleton<IDomainEventHandler<TestEvent>>(new AfterHandler(log));

        using ServiceProvider sp = services.BuildServiceProvider();
        DomainEventDispatcher dispatcher = new(sp);

        await dispatcher.DispatchAsync([new TestEvent(1)], DomainEventTiming.AfterCommit);

        Assert.Equal(["After:1"], log);
    }
}
