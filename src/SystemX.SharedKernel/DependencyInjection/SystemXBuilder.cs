using SystemX.SharedKernel.Guards;
using Microsoft.Extensions.DependencyInjection;

namespace SystemX.SharedKernel.DependencyInjection;

internal sealed class SystemXBuilder : ISystemXBuilder
{
    public SystemXBuilder(IServiceCollection services, SystemXModuleRegistry modules)
    {
        Services = Guard.Against.Null(services);
        Modules = Guard.Against.Null(modules);
        Registry = modules;
    }

    public IServiceCollection Services { get; }

    public ISystemXModuleRegistry Modules { get; }

    internal SystemXModuleRegistry Registry { get; }
}
