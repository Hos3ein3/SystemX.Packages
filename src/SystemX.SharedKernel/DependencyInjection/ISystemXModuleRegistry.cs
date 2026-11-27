using System.Collections.Generic;

namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Tracks registered SystemX modules in a thread-safe manner to prevent duplicate module registrations.
/// </summary>
public interface ISystemXModuleRegistry
{
    /// <summary>
    /// Gets the names of all modules registered so far.
    /// </summary>
    IReadOnlyCollection<string> RegisteredModules { get; }

    /// <summary>
    /// Determines whether <paramref name="moduleName"/> has already been registered.
    /// </summary>
    bool IsRegistered(string moduleName);

    /// <summary>
    /// Attempts to register <paramref name="moduleName"/>.
    /// Returns <see langword="true"/> if newly registered; <see langword="false"/> if already registered.
    /// </summary>
    bool TryRegister(string moduleName);
}
