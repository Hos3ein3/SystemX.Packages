using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.SharedKernel.Tests.Ids;

public sealed class IdGeneratorTests
{
    [Fact]
    public void GuidV7_IsVersion7AndTimeOrdered()
    {
        FixedClock clock = new(new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero));
        GuidV7IdGenerator gen = new(clock);

        Guid first = gen.NewId();
        clock.Advance(TimeSpan.FromMilliseconds(5));
        Guid second = gen.NewId();

        Assert.Equal(7, first.Version);
        Assert.Equal(7, second.Version);
        Assert.True(first < second);
    }

    [Fact]
    public void LongIdGenerator_IsStrictlyIncreasingAndThreadSafe()
    {
        FixedClock clock = new(new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero));
        LongIdGenerator gen = new(nodeId: 42, clock: clock);

        long a = gen.NewId();
        long b = gen.NewId();
        Assert.True(a < b);

        ConcurrentBag<long> ids = [];
        Parallel.For(0, 5000, _ => ids.Add(gen.NewId()));

        Assert.Equal(5000, ids.Count);
        Assert.Equal(5000, new System.Collections.Generic.HashSet<long>(ids).Count);
    }

    [Fact]
    public void StaticAndOtherGenerators_ProduceValidIds()
    {
        Assert.Equal(4, IdGenerator.NewGuidV4().Version);
        Assert.Equal(7, IdGenerator.NewGuid().Version);
        Assert.Equal(32, IdGenerator.NewStringId().Length);
        Assert.True(IdGenerator.NewLongId() > 0);

        FixedClock clock = new();
        DateTimeOffsetIdGenerator tsGen = new(clock);
        Assert.Equal(clock.UtcNow, tsGen.NewId());
    }
}
