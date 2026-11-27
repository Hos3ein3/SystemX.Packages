using System;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Maps logical integration event type names and schema versions to CLR <see cref="Type"/> instances.
/// </summary>
public interface IIntegrationEventTypeRegistry
{
    /// <summary>
    /// Resolves the CLR <see cref="Type"/> for <paramref name="eventTypeName"/> and <paramref name="eventVersion"/>,
    /// or <see langword="null"/> if not registered.
    /// </summary>
    Type? Resolve(string eventTypeName, int eventVersion = 1);
}
