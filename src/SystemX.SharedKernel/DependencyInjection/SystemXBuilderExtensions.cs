using System;
using Microsoft.Extensions.DependencyInjection;
using SystemX.SharedKernel.Guards;

namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Extension methods on <see cref="ISystemXBuilder"/> for SystemX module authors.
/// </summary>
public static class SystemXBuilderExtensions
{
    /// <summary>
    /// Attempts to begin registration of <paramref name="moduleName"/>.
    /// Returns <see langword="false"/> if the module is already registered so callers can return early.
    /// </summary>
    public static bool TryBeginModule(this ISystemXBuilder builder, string moduleName)
    {
        Guard.Against.Null(builder);
        Guard.Against.NullOrWhiteSpace(moduleName);
        return builder.Modules.TryRegister(moduleName);
    }

    /// <summary>
    /// Declares that <paramref name="requiredBy"/> requires <paramref name="requiredModule"/>.
    /// Checked at startup by <see cref="ServiceProviderExtensions.ValidateSystemXRegistrations"/>.
    /// </summary>
    public static ISystemXBuilder RequireModule(
        this ISystemXBuilder builder,
        string requiredModule,
        string requiredBy)
    {
        Guard.Against.Null(builder);
        Guard.Against.NullOrWhiteSpace(requiredModule);
        Guard.Against.NullOrWhiteSpace(requiredBy);

        if (builder is SystemXBuilder concrete)
        {
            concrete.Registry.AddRequirement(requiredModule, requiredBy);
        }

        return builder;
    }

    /// <summary>
    /// Configures options of type <typeparamref name="TOptions"/> on <see cref="ISystemXBuilder.Services"/>.
    /// </summary>
    public static ISystemXBuilder Configure<TOptions>(
        this ISystemXBuilder builder,
        Action<TOptions> configure)
        where TOptions : class
    {
        Guard.Against.Null(builder);
        Guard.Against.Null(configure);

        builder.Services.Configure(configure);
        return builder;
    }
}
