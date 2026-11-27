using Microsoft.Extensions.DependencyInjection;

namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Builder contract for configuring SystemX modules on an <see cref="IServiceCollection"/>.
/// </summary>
public interface ISystemXBuilder
{
    /// <summary>
    /// Gets the underlying <see cref="IServiceCollection"/>.
    /// </summary>
    IServiceCollection Services { get; }

    /// <summary>
    /// Gets the module registry used to guard against duplicate registrations and track module dependencies.
    /// </summary>
    ISystemXModuleRegistry Modules { get; }
}
