using System;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.SharedKernel.Tests.Time;

public sealed class FixedClockTests
{
    [Fact]
    public void Constructor_NormalizesToUtc()
    {
        DateTimeOffset localOffset = new(2026, 6, 15, 12, 0, 0, TimeSpan.FromHours(2));
        FixedClock clock = new(localOffset);

        Assert.Equal(TimeSpan.Zero, clock.UtcNow.Offset);
        Assert.Equal(10, clock.UtcNow.Hour);
        Assert.Equal(new DateOnly(2026, 6, 15), clock.Today);
    }

    [Fact]
    public void Advance_MovesTimeForward()
    {
        DateTimeOffset start = new(2026, 1, 1, 23, 0, 0, TimeSpan.Zero);
        FixedClock clock = new(start);

        clock.Advance(TimeSpan.FromHours(2));

        Assert.Equal(new DateTimeOffset(2026, 1, 2, 1, 0, 0, TimeSpan.Zero), clock.UtcNow);
        Assert.Equal(new DateOnly(2026, 1, 2), clock.Today);
        Assert.Equal(clock.UtcNow, clock.AsTimeProvider().GetUtcNow());
    }

    [Fact]
    public void Set_ReplacesCurrentTime()
    {
        FixedClock clock = new();
        DateTimeOffset target = new(2027, 3, 20, 8, 15, 0, TimeSpan.Zero);

        clock.Set(target);

        Assert.Equal(target, clock.UtcNow);
    }
}
