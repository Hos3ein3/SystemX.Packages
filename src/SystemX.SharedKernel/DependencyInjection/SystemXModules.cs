namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Well-known SystemX module name constants for <see cref="ISystemXModuleRegistry"/>.
/// </summary>
public static class SystemXModules
{
    /// <summary>Core SharedKernel module.</summary>
    public const string SharedKernel = "SharedKernel";

    /// <summary>Application CQRS, validation, and decorator pipeline module.</summary>
    public const string Application = "Application";

    /// <summary>Persistence (repositories, unit of work, outbox/inbox stores) module.</summary>
    public const string Persistence = "Persistence";

    /// <summary>Distributed messaging module.</summary>
    public const string Messaging = "Messaging";

    /// <summary>In-memory messaging module.</summary>
    public const string InMemoryMessaging = "InMemoryMessaging";
}
