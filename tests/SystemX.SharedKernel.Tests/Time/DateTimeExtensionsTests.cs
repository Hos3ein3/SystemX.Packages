using System;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.SharedKernel.Tests.Time;

public sealed class DateTimeExtensionsTests
{
    [Fact]
    public void EnsureUtc_Unspecified_MarksAsUtc()
    {
        DateTime dt = new(2026, 4, 5, 10, 20, 30, DateTimeKind.Unspecified);
        DateTime result = dt.EnsureUtc();

        Assert.Equal(DateTimeKind.Utc, result.Kind);
        Assert.Equal(dt.Ticks, result.Ticks);
    }

    [Fact]
    public void StartAndEndOfDayUtc_ReturnsExactDayBoundaries()
    {
        DateTime dt = new(2026, 4, 5, 15, 45, 12, DateTimeKind.Utc);

        DateTime start = dt.StartOfDayUtc();
        DateTime end = dt.EndOfDayUtc();

        Assert.Equal(new DateTime(2026, 4, 5, 0, 0, 0, DateTimeKind.Utc), start);
        Assert.Equal(new DateTime(2026, 4, 5, 23, 59, 59, 999, DateTimeKind.Utc).AddTicks(9999), end);
    }

    [Fact]
    public void DateTimeOffset_StartAndEndOfDayUtc_ReturnsUtcBoundaries()
    {
        DateTimeOffset dto = new(2026, 4, 5, 15, 45, 12, TimeSpan.Zero);

        DateTimeOffset start = dto.StartOfDayUtc();
        DateTimeOffset end = dto.EndOfDayUtc();

        Assert.Equal(new DateTimeOffset(2026, 4, 5, 0, 0, 0, TimeSpan.Zero), start);
        Assert.Equal(start.AddDays(1).AddTicks(-1), end);
    }
}
