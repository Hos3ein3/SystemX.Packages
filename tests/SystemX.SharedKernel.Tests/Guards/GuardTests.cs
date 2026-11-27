using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.SharedKernel.Tests.Guards;

public sealed class GuardTests
{
    [Fact]
    public void Null_And_StringGuards_ReturnValueOrThrow()
    {
        string name = "Alice";
        Assert.Equal("Alice", Guard.Against.Null(name));
        Assert.Equal("Alice", Guard.Against.NullOrEmpty(name));
        Assert.Equal("Alice", Guard.Against.NullOrWhiteSpace(name));

        string? nullStr = null;
        ArgumentNullException ex = Assert.Throws<ArgumentNullException>(() => Guard.Against.Null(nullStr));
        Assert.Equal(nameof(nullStr), ex.ParamName);

        Assert.Throws<ArgumentException>(() => Guard.Against.NullOrEmpty(string.Empty));
        Assert.Throws<ArgumentException>(() => Guard.Against.NullOrWhiteSpace("   "));
    }

    [Fact]
    public void Collection_Default_And_GuidGuards_Work()
    {
        int[] items = [1, 2];
        Assert.Same(items, Guard.Against.NullOrEmpty(items));
        Assert.Throws<ArgumentException>(() => Guard.Against.NullOrEmpty(Array.Empty<int>()));

        Assert.Equal(5, Guard.Against.Default(5));
        Assert.Throws<ArgumentException>(() => Guard.Against.Default(0));

        Guid id = Guid.NewGuid();
        Assert.Equal(id, Guard.Against.EmptyGuid(id));
        Assert.Throws<ArgumentException>(() => Guard.Against.EmptyGuid(Guid.Empty));
    }

    [Fact]
    public void Numeric_And_RangeGuards_Work()
    {
        Assert.Equal(5, Guard.Against.OutOfRange(5, 1, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.OutOfRange(11, 1, 10));

        Assert.Equal(0, Guard.Against.Negative(0));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.Negative(-1));

        Assert.Equal(1, Guard.Against.NegativeOrZero(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.NegativeOrZero(0));

        Assert.Equal(1, Guard.Against.Zero(1));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.Zero(0));

        Assert.Equal(5, Guard.Against.GreaterThan(5, 10));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.GreaterThan(11, 10));

        Assert.Equal(10, Guard.Against.LessThan(10, 5));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.LessThan(4, 5));
    }

    [Fact]
    public void Length_Format_Predicate_Enum_And_DateGuards_Work()
    {
        Assert.Equal("abc", Guard.Against.MinLength("abc", 3));
        Assert.Throws<ArgumentException>(() => Guard.Against.MinLength("ab", 3));

        Assert.Equal("abc", Guard.Against.MaxLength("abc", 3));
        Assert.Throws<ArgumentException>(() => Guard.Against.MaxLength("abcd", 3));

        Regex digits = new("^[0-9]+$");
        Assert.Equal("123", Guard.Against.InvalidFormat("123", digits));
        Assert.Throws<ArgumentException>(() => Guard.Against.InvalidFormat("12a", digits));

        Assert.Equal(4, Guard.Against.InvalidInput(4, x => x % 2 == 0, "Must be even"));
        Assert.Throws<ArgumentException>(() => Guard.Against.InvalidInput(3, x => x % 2 == 0, "Must be even"));

        Assert.Equal(ErrorType.NotFound, Guard.Against.EnumOutOfRange(ErrorType.NotFound));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.EnumOutOfRange((ErrorType)999));

        FixedClock clock = new(new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero));
        DateTimeOffset future = clock.UtcNow.AddHours(1);
        DateTimeOffset past = clock.UtcNow.AddHours(-1);

        Assert.Equal(future, Guard.Against.PastDate(future, clock));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.PastDate(past, clock));

        Assert.Equal(past, Guard.Against.FutureDate(past, clock));
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Against.FutureDate(future, clock));
    }
}
