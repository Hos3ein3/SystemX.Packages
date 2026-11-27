using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;

namespace SystemX.SharedKernel.DependencyInjection;

internal sealed class SystemXModuleRegistry : ISystemXModuleRegistry, ISystemXValidator
{
    private readonly ConcurrentDictionary<string, byte> _modules = new(StringComparer.OrdinalIgnoreCase);
    private readonly ConcurrentDictionary<(string RequiredModule, string RequiredBy), byte> _requirements = new();

    public IReadOnlyCollection<string> RegisteredModules => _modules.Keys.ToArray();

    public bool IsRegistered(string moduleName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);
        return _modules.ContainsKey(moduleName);
    }

    public bool TryRegister(string moduleName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(moduleName);
        return _modules.TryAdd(moduleName, 0);
    }

    public void AddRequirement(string requiredModule, string requiredBy)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requiredModule);
        ArgumentException.ThrowIfNullOrWhiteSpace(requiredBy);

        if (!IsRegistered(requiredModule))
        {
            _requirements.TryAdd((requiredModule, requiredBy), 0);
        }
    }

    public IReadOnlyList<string> Validate()
    {
        List<string> missing = [];
        foreach ((string requiredModule, string requiredBy) in _requirements.Keys)
        {
            if (!IsRegistered(requiredModule))
            {
                missing.Add($"Module '{requiredModule}' (required by '{requiredBy}') is not registered.");
            }
        }

        return missing;
    }
}
