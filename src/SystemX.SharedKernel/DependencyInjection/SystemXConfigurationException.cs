using System;
using System.Collections.Generic;

namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Exception thrown by <see cref="ServiceProviderExtensions.ValidateSystemXRegistrations"/>
/// when one or more required SystemX modules were never registered.
/// </summary>
public sealed class SystemXConfigurationException : Exception
{
    /// <summary>
    /// Gets the machine-readable error code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the list of missing module messages.
    /// </summary>
    public IReadOnlyList<string> MissingModules { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="SystemXConfigurationException"/>.
    /// </summary>
    public SystemXConfigurationException(
        IReadOnlyList<string> missingModules,
        string code = "SystemX.MissingModules")
        : base($"SystemX configuration validation failed: {string.Join(" ", missingModules ?? throw new ArgumentNullException(nameof(missingModules)))}")
    {
        Code = code;
        MissingModules = missingModules;
    }
}
