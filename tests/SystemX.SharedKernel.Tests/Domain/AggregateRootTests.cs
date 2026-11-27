using System;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.SharedKernel.Tests.Domain;

public sealed class AggregateRootTests
{
    private sealed record OrderPlacedEvent(Guid OrderId, IClock Clock) : BaseDomainEvent(Clock);

    private sealed class OrderAggregate : AggregateRoot
    {
        public OrderAggregate(Guid id) : base(id) { }

        public void Place(IClock clock) => AddDomainEvent(new OrderPlacedEvent(Id, clock));
        public bool Unplace(IDomainEvent evt) => RemoveDomainEvent(evt);
    }

    [Fact]
    public void DomainEvents_CanBeAddedRemovedCleared_AndAccessedViaIHasDomainEvents()
    {
        FixedClock clock = new();
        OrderAggregate order = new(Guid.NewGuid());
        order.Place(clock);

        IHasDomainEvents hasEvents = order;
        Assert.Single(hasEvents.DomainEvents);

        IDomainEvent evt = Assert.Single(hasEvents.DomainEvents);
        Assert.Equal(clock.UtcNow, evt.OccurredOnUtc);

        Assert.True(order.Unplace(evt));
        Assert.Empty(hasEvents.DomainEvents);

        order.Place(clock);
        Assert.Single(hasEvents.DomainEvents);

        hasEvents.ClearDomainEvents();
        Assert.Empty(hasEvents.DomainEvents);
    }
}
