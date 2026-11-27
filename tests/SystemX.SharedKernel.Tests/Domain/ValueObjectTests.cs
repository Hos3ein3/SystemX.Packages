using System.Collections.Generic;
using SystemX.SharedKernel.Domain;
using Xunit;

namespace SystemX.SharedKernel.Tests.Domain;

public sealed class ValueObjectTests
{
    private sealed class StreetAddress(string street, string city) : ValueObject
    {
        public string Street { get; } = street;
        public string City { get; } = city;

        protected override IEnumerable<object?> GetEqualityComponents()
        {
            yield return Street;
            yield return City;
        }
    }

    [Fact]
    public void ValueObjectsWithSameComponents_AreEqual()
    {
        StreetAddress a = new("123 Main", "Berlin");
        StreetAddress b = new("123 Main", "Berlin");
        StreetAddress c = new("456 Side", "Berlin");

        Assert.Equal(a, b);
        Assert.True(a == b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.NotEqual(a, c);
        Assert.True(a != c);
    }
}
