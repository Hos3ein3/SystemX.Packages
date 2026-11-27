using System;
using SystemX.SharedKernel.Domain;
using Xunit;

namespace SystemX.SharedKernel.Tests.Domain;

public sealed class BaseEntityTests
{
    private sealed class SampleEntity : BaseEntity
    {
        public SampleEntity() { }
        public SampleEntity(Guid id) : base(id) { }
    }

    private sealed class OtherEntity : BaseEntity
    {
        public OtherEntity(Guid id) : base(id) { }
    }

    [Fact]
    public void EntitiesWithSameIdAndType_AreEqual()
    {
        Guid id = Guid.NewGuid();
        SampleEntity a = new(id);
        SampleEntity b = new(id);

        Assert.Equal(a, b);
        Assert.True(a == b);
        Assert.False(a != b);
        Assert.Equal(a.GetHashCode(), b.GetHashCode());
        Assert.False(a.IsTransient());
    }

    [Fact]
    public void TransientEntities_AreNeverEqual()
    {
        SampleEntity a = new();
        SampleEntity b = new();

        Assert.True(a.IsTransient());
        Assert.NotEqual(a, b);
        Assert.True(a != b);
    }

    [Fact]
    public void EntitiesOfDifferentTypesWithSameId_AreNotEqual()
    {
        Guid id = Guid.NewGuid();
        SampleEntity a = new(id);
        OtherEntity b = new(id);

        Assert.False(a.Equals(b));
    }

    [Fact]
    public void StronglyTypedId_PreservesValueAndEquality()
    {
        OrderId id1 = new(Guid.NewGuid());
        OrderId id2 = new(id1.Value);

        Assert.Equal(id1, id2);
        Assert.Equal(id1.Value.ToString(), id1.ToString());
    }

    private sealed record OrderId(Guid Value) : StronglyTypedId<Guid>(Value);
}
