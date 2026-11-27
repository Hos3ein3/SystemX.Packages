using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using SystemX.Application.Dispatching;
using SystemX.Application.Exceptions;
using SystemX.Application.Handlers;
using SystemX.Application.Tests.Fakes;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;
using Xunit;
using AppContext = SystemX.Application.Context.AppContext;

namespace SystemX.Application.Tests.Handlers;

public sealed class TransactionSaveRollbackCommandHandlerTests
{
    private sealed record CreateOrderCommand(bool ShouldFail, bool ThrowDomain, bool ThrowUnhandled) : ICommand<string>;
    private sealed record OrderCreatedDomainEvent(string OrderId) : BaseDomainEvent(new FixedClock());
    private sealed record OrderCreatedIntegrationEvent(string OrderId) : BaseIntegrationEvent(new FixedClock());

    private sealed class OrderMapper : IIntegrationEventMapper<OrderCreatedDomainEvent>
    {
        public IEnumerable<IIntegrationEvent> Map(OrderCreatedDomainEvent domainEvent)
        {
            yield return new OrderCreatedIntegrationEvent(domainEvent.OrderId);
        }
    }

    private sealed class Handler(
        ILogger logger,
        IClock clock,
        AppContext appContext,
        ITransactionalUnitOfWork uow,
        IExceptionToErrorMapper mapper,
        IServiceProvider sp,
        FakeDomainEventCollector collector,
        List<string> trace)
        : TransactionSaveRollbackCommandHandler<CreateOrderCommand, string>(logger, clock, appContext, uow, mapper, sp)
    {
        protected override ValueTask<Result<string>> ExecuteAsync(CreateOrderCommand command, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            trace.Add("Execute");
            collector.Add(new OrderCreatedDomainEvent("ORD-1"));

            if (command.ThrowDomain)
            {
                throw new BaseDomainException("Invalid order", "Orders.Invalid");
            }

            if (command.ThrowUnhandled)
            {
                throw new InvalidOperationException("Boom");
            }

            if (command.ShouldFail)
            {
                return ValueTask.FromResult<Result<string>>(Error.Validation("Orders.Bad", "Bad"));
            }

            return ValueTask.FromResult<Result<string>>("ORD-1");
        }
    }

    [Fact]
    public async Task HandleAsync_OnSuccess_WritesOutboxSavesCommitsAndClearsEvents()
    {
        FakeTransactionalUnitOfWork uow = new();
        FakeDomainEventCollector collector = new();
        FakeOutboxStore outbox = new();
        List<string> trace = [];

        ServiceCollection services = new();
        services.AddSingleton<IDomainEventCollector>(collector);
        services.AddSingleton<IOutboxStore>(outbox);
        services.AddSingleton<IMessageSerializer, FakeMessageSerializer>();
        services.AddSingleton<ICorrelationContext, FakeCorrelationContext>();
        services.AddSingleton<ITenantProvider>(NoTenantProvider.Instance);
        services.AddSingleton<IIntegrationEventMapper<OrderCreatedDomainEvent>, OrderMapper>();
        services.AddSingleton<IDomainEventDispatcher>(sp => new DomainEventDispatcher(sp));

        using ServiceProvider sp = services.BuildServiceProvider();
        AppContext ctx = new(AnonymousCurrentUser.Instance, NoTenantProvider.Instance, new FakeCorrelationContext());
        Handler handler = new(new FakeLogger<Handler>(), new FixedClock(), ctx, uow, new DomainExceptionMapper(), sp, collector, trace);

        Result<string> result = await handler.HandleAsync(new CreateOrderCommand(false, false, false));

        Assert.Equal("ORD-1", result.ValueOrThrow());
        Assert.Equal(["BeginTransaction", "SaveChanges", "Commit", "Dispose"], uow.Calls);
        Assert.Single(outbox.Messages);
        Assert.Equal("corr-1", outbox.Messages[0].CorrelationId);
        Assert.True(collector.Cleared);
    }

    [Fact]
    public async Task HandleAsync_OnFailureOrMappedException_RollsBackAndDoesNotSave()
    {
        FakeTransactionalUnitOfWork uow = new();
        FakeDomainEventCollector collector = new();
        AppContext ctx = new(AnonymousCurrentUser.Instance, NoTenantProvider.Instance, new FakeCorrelationContext());

        Handler handler = new(new FakeLogger<Handler>(), new FixedClock(), ctx, uow, new DomainExceptionMapper(), new ServiceCollection().BuildServiceProvider(), collector, []);

        Result<string> failed = await handler.HandleAsync(new CreateOrderCommand(true, false, false));
        Assert.True(failed.IsFailure);
        Assert.Equal(["BeginTransaction", "Rollback", "Dispose"], uow.Calls);
        Assert.False(collector.Cleared);

        uow.Calls.Clear();
        Result<string> mapped = await handler.HandleAsync(new CreateOrderCommand(false, true, false));
        Assert.True(mapped.IsFailure);
        Assert.Equal("Orders.Invalid", mapped.GetErrors()[0].Code);
        Assert.Equal(["BeginTransaction", "Rollback", "Dispose"], uow.Calls);

        uow.Calls.Clear();
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            handler.HandleAsync(new CreateOrderCommand(false, false, true)).AsTask());
        Assert.Equal(["BeginTransaction", "Rollback", "Dispose"], uow.Calls);
    }

    [Fact]
    public async Task HandleAsync_OnCancellation_RollsBackAndPropagates()
    {
        FakeTransactionalUnitOfWork uow = new();
        FakeDomainEventCollector collector = new();
        AppContext ctx = new(AnonymousCurrentUser.Instance, NoTenantProvider.Instance, new FakeCorrelationContext());
        Handler handler = new(new FakeLogger<Handler>(), new FixedClock(), ctx, uow, new DomainExceptionMapper(), new ServiceCollection().BuildServiceProvider(), collector, []);

        using CancellationTokenSource cts = new();
        cts.Cancel();

        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            handler.HandleAsync(new CreateOrderCommand(false, false, false), cts.Token).AsTask());
    }
}
