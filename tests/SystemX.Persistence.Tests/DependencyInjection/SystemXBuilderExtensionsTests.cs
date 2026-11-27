using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SystemX.Persistence.DependencyInjection;
using SystemX.Persistence.Options;
using SystemX.SharedKernel.DependencyInjection;
using Xunit;

namespace SystemX.Persistence.Tests.DependencyInjection;

public sealed class SystemXBuilderExtensionsTests
{
    [Fact]
    public void AddPersistence_CalledTwice_DoesNotDuplicateAndValidatesOptions()
    {
        ServiceCollection services = new();
        ISystemXBuilder builder = services.AddSystemX()
            .AddPersistence(o => o.DefaultSchema = "app");

        int countAfterFirst = services.Count;
        builder.AddPersistence(o => o.DefaultSchema = "ignored");

        Assert.Equal(countAfterFirst, services.Count);
        Assert.True(builder.Modules.IsRegistered(SystemXModules.Persistence));

        using ServiceProvider sp = services.BuildServiceProvider();
        Assert.Equal("app", sp.GetRequiredService<IOptions<PersistenceOptions>>().Value.DefaultSchema);
    }
}
