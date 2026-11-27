using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using SystemX.SharedKernel.DependencyInjection;
using Xunit;

namespace SystemX.SharedKernel.Tests.DependencyInjection;

public sealed class SystemXBuilderTests
{
    private sealed class CustomOptions
    {
        public int Retries { get; set; }
    }

    [Fact]
    public void AddSystemX_CalledTwice_ReturnsSameBuilderAndDoesNotDuplicateServices()
    {
        ServiceCollection services = new();

        ISystemXBuilder first = services.AddSystemX(o => o.ApplicationName = "Orders");
        int countAfterFirst = services.Count;

        ISystemXBuilder second = services.AddSystemX();

        Assert.Same(first, second);
        Assert.Equal(countAfterFirst, services.Count);
        Assert.True(first.Modules.IsRegistered(SystemXModules.SharedKernel));
    }

    [Fact]
    public void TryBeginModule_ReturnsFalseOnSecondCall_AndIsThreadSafe()
    {
        ServiceCollection services = new();
        ISystemXBuilder builder = services.AddSystemX();

        Assert.True(builder.TryBeginModule("CustomModule"));
        Assert.False(builder.TryBeginModule("CustomModule"));

        int successCount = 0;
        Parallel.For(0, 100, _ =>
        {
            if (builder.TryBeginModule("ConcurrentModule"))
            {
                System.Threading.Interlocked.Increment(ref successCount);
            }
        });

        Assert.Equal(1, successCount);
    }

    [Fact]
    public void RequireModule_And_ValidateSystemXRegistrations_ReportMissingModules()
    {
        ServiceCollection services = new();
        ISystemXBuilder builder = services.AddSystemX();
        builder.RequireModule(SystemXModules.Persistence, SystemXModules.Application);

        using ServiceProvider missingProvider = services.BuildServiceProvider();
        SystemXConfigurationException ex = Assert.Throws<SystemXConfigurationException>(
            () => missingProvider.ValidateSystemXRegistrations());

        Assert.Equal("SystemX.MissingModules", ex.Code);
        Assert.Single(ex.MissingModules);
        Assert.Contains(SystemXModules.Persistence, ex.MissingModules[0]);

        // Once the module is registered, validation passes
        Assert.True(builder.TryBeginModule(SystemXModules.Persistence));
        using ServiceProvider validProvider = services.BuildServiceProvider();
        validProvider.ValidateSystemXRegistrations();
    }

    [Fact]
    public void Configure_ConfiguresOptionsOnBuilderServices()
    {
        ServiceCollection services = new();
        ISystemXBuilder builder = services.AddSystemX(o => o.ApplicationName = "Billing");
        builder.Configure<CustomOptions>(o => o.Retries = 5);

        using ServiceProvider sp = services.BuildServiceProvider();
        Assert.Equal("Billing", sp.GetRequiredService<IOptions<SystemXOptions>>().Value.ApplicationName);
        Assert.Equal(5, sp.GetRequiredService<IOptions<CustomOptions>>().Value.Retries);
    }
}
