using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Application.DependencyInjection;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.Application.Tests.DependencyInjection;

public sealed class SystemXBuilderExtensionsTests
{
    private interface IMissingService;

    private sealed record SampleCmd : ICommand;

    private sealed class HandlerWithMissingDep(IMissingService missing) : ICommandHandler<SampleCmd>
    {
        private readonly IMissingService _missing = missing;

        public ValueTask<Result> HandleAsync(SampleCmd command, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(_missing is null ? Result.Fail(Error.Unexpected("X.Y", "null")) : Result.Success());
    }

    [Fact]
    public void AddApplication_EmptyAssemblies_ThrowsArgumentException()
    {
        ServiceCollection services = new();
        ISystemXBuilder builder = services.AddSystemX();
        Assert.Throws<ArgumentException>(() => builder.AddApplication());
    }

    [Fact]
    public void AddApplication_CalledTwice_DoesNotDuplicateRegistrations()
    {
        ServiceCollection services = new();
        ISystemXBuilder builder = services.AddSystemX()
            .AddApplicationFromAssemblyContaining<SystemXBuilderExtensionsTests>();

        int countAfterFirst = services.Count;
        builder.AddApplicationFromAssemblyContaining<SystemXBuilderExtensionsTests>();

        Assert.Equal(countAfterFirst, services.Count);
        Assert.True(builder.Modules.IsRegistered(SystemXModules.Application));
    }

    [Fact]
    public void AddApplication_RequiresPersistenceModule()
    {
        ServiceCollection services = new();
        services.AddSystemX()
            .AddApplicationFromAssemblyContaining<SystemXBuilderExtensionsTests>();

        using ServiceProvider sp = services.BuildServiceProvider();
        SystemXConfigurationException ex = Assert.Throws<SystemXConfigurationException>(
            () => sp.ValidateSystemXRegistrations());

        Assert.Contains(ex.MissingModules, m => m.Contains(SystemXModules.Persistence));
    }

    [Fact]
    public void FindMissingDependencies_DetectsUnregisteredDependency()
    {
        ServiceCollection services = new();
        services.AddScoped<ICommandHandler<SampleCmd>, HandlerWithMissingDep>();

        IReadOnlyList<(Type HandlerType, Type MissingDependency)> missing =
            HandlerDependencyValidator.FindMissingDependencies(services);

        Assert.Single(missing);
        Assert.Equal(typeof(HandlerWithMissingDep), missing[0].HandlerType);
        Assert.Equal(typeof(IMissingService), missing[0].MissingDependency);
    }
}
