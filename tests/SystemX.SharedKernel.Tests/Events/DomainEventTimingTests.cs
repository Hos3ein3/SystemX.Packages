using SystemX.SharedKernel.Events;
using Xunit;

namespace SystemX.SharedKernel.Tests.Events;

public sealed class DomainEventTimingTests
{
    [Fact]
    public void DomainEventTiming_HasExpectedValues()
    {
        Assert.Equal(0, (int)DomainEventTiming.BeforeCommit);
        Assert.Equal(1, (int)DomainEventTiming.AfterCommit);
    }
}
