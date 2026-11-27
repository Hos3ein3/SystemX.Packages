using System;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.SharedKernel.Tests.Time;

public sealed class SystemClockTests
{
    [Fact]
    public void Instance_ReturnsSystemTimeProvider()
    {
        Assert.Same(TimeProvider.System, SystemClock.Instance.AsTimeProvider());
    }

    [Fact]
    public void CustomTimeProvider_IsUsedForAllProperties()
    {
        DateTimeOffset expected = new(2026, 5, 10, 14, 30, 0, TimeSpan.Zero);
        StubTimeProvider provider = new(expected);
        SystemClock clock = new(provider);

        Assert.Equal(expected, clock.UtcNow);
        Assert.Equal(expected.UtcDateTime, clock.UtcDateTime);
        Assert.Equal(DateTimeKind.Utc, clock.UtcDateTime.Kind);
        Assert.Equal(new DateOnly(2026, 5, 10), clock.Today);
        Assert.Same(provider, clock.AsTimeProvider());
    }

    private sealed class StubTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }
}
