using SystemX.SharedKernel.Tenancy;
using Xunit;

namespace SystemX.SharedKernel.Tests.Tenancy;

public sealed class TenantInfoTests
{
    [Fact]
    public void ToString_RedactsConnectionString()
    {
        TenantInfo info = new(
            Id: "tenant-1",
            Name: "Acme Corp",
            Model: TenancyModel.Database,
            Identifier: "acme",
            ConnectionString: "Server=prod;Password=super-secret-password;");

        string printed = info.ToString();

        Assert.DoesNotContain("super-secret-password", printed);
        Assert.Contains("ConnectionString = ***", printed);
        Assert.Contains("Acme Corp", printed);
    }
}
