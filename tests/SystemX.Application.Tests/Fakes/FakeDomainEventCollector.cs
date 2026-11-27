using System.Collections.Generic;
using SystemX.SharedKernel.Events;
using SystemX.SharedKernel.Repositories;

namespace SystemX.Application.Tests.Fakes;

public sealed class FakeDomainEventCollector : IDomainEventCollector
{
    private readonly List<IDomainEvent> _events = [];

    public bool Cleared { get; private set; }

    public void Add(IDomainEvent evt) => _events.Add(evt);

    public IReadOnlyList<IDomainEvent> Collect() => _events.ToArray();

    public void Clear()
    {
        Cleared = true;
        _events.Clear();
    }
}
