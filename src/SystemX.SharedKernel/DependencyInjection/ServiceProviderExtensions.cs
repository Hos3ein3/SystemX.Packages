using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using SystemX.SharedKernel.Guards;

namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Host-neutral startup validation extensions for <see cref="IServiceProvider"/>.
/// </summary>
public static class ServiceProviderExtensions
{
    /// <summary>
    /// Runs all registered <see cref="ISystemXValidator"/> instances and throws
    /// <see cref="SystemXConfigurationException"/> if any required modules are missing.
    /// </summary>
    public static void ValidateSystemXRegistrations(this IServiceProvider provider)
    {
        Guard.Against.Null(provider);

        List<string> errors = [];
        foreach (ISystemXValidator validator in provider.GetServices<ISystemXValidator>())
        {
            errors.AddRange(validator.Validate());
        }

        if (errors.Count > 0)
        {
            throw new SystemXConfigurationException(errors);
        }
    }
}
