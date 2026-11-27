using System;

namespace SystemX.Persistence.Options;

/// <summary>
/// Provider-neutral configuration options for SystemX persistence.
/// </summary>
public sealed class PersistenceOptions
{
    /// <summary>Gets or sets the default database schema for persistence tables.</summary>
    public string DefaultSchema { get; set; } = PersistenceNames.DefaultSchema;

    /// <summary>Gets or sets whether automatic audit stamping is enabled. Defaults to <see langword="true"/>.</summary>
    public bool EnableAudit { get; set; } = true;

    /// <summary>Gets or sets whether soft-delete conversion and query filters are enabled. Defaults to <see langword="true"/>.</summary>
    public bool EnableSoftDelete { get; set; } = true;

    /// <summary>Gets or sets whether multi-tenancy enforcement and query filters are enabled. Defaults to <see langword="true"/>.</summary>
    public bool EnableMultiTenancy { get; set; } = true;

    /// <summary>Gets or sets whether optimistic concurrency token generation is enabled. Defaults to <see langword="true"/>.</summary>
    public bool EnableConcurrencyTokens { get; set; } = true;

    /// <summary>Gets or sets whether automatic client-side ID generation is enabled. Defaults to <see langword="true"/>.</summary>
    public bool EnableIdGeneration { get; set; } = true;

    /// <summary>Gets or sets whether domain event collection is enabled. Defaults to <see langword="true"/>.</summary>
    public bool DomainEventCollection { get; set; } = true;

    /// <summary>Gets or sets whether infrastructure tables (Outbox, Inbox, Idempotency) are configured in the model. Defaults to <see langword="true"/>.</summary>
    public bool EnableInfrastructureTables { get; set; } = true;

    /// <summary>Gets or sets the fallback user identifier when no authenticated user is present. Defaults to <c>"system"</c>.</summary>
    public string SystemUserFallback { get; set; } = "system";

    /// <summary>Gets or sets the threshold above which database commands are logged as slow. Defaults to 500 ms.</summary>
    public TimeSpan SlowCommandThreshold { get; set; } = TimeSpan.FromMilliseconds(500);

    /// <summary>Gets or sets whether <see cref="DateTimeOffset"/> values are normalized to UTC on save. Defaults to <see langword="true"/>.</summary>
    public bool UseUtcDateTimeOffset { get; set; } = true;

    /// <summary>Gets or sets whether enums are stored as strings by convention. Defaults to <see langword="true"/>.</summary>
    public bool StoreEnumsAsStrings { get; set; } = true;
}
