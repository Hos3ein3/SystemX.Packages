using System;
using SystemX.SharedKernel.Tenancy;
using Xunit;

namespace SystemX.SharedKernel.Tests.Tenancy;

public sealed class TenantIdTests
{
    [Fact]
    public void TenantId_ValidatesNonWhiteSpace_AndSupportsImplicitConversions()
    {
        TenantId id = " acme ";
        Assert.Equal("acme", id.Value);
        Assert.False(id.IsEmpty);
        Assert.False(id.IsHost);

        string asString = id;
        Assert.Equal("acme", asString);

        Assert.True(TenantId.Empty.IsEmpty);
        Assert.True(TenantId.Host.IsHost);
        Assert.Throws<ArgumentException>(() => new TenantId("   "));
    }
}
