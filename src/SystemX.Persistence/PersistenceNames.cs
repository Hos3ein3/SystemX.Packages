namespace SystemX.Persistence;

/// <summary>
/// Default table names, schema names, and module identifiers for SystemX persistence.
/// </summary>
public static class PersistenceNames
{
    /// <summary>Default database schema for SystemX tables.</summary>
    public const string DefaultSchema = "dbo";

    /// <summary>Default table name for transactional outbox messages.</summary>
    public const string OutboxTable = "OutboxMessages";

    /// <summary>Default table name for transactional inbox messages.</summary>
    public const string InboxTable = "InboxMessages";

    /// <summary>Default table name for idempotency records.</summary>
    public const string IdempotencyTable = "IdempotencyRecords";

    /// <summary>Module name used by <c>SystemX.Persistence.EfCore</c> in <c>ISystemXModuleRegistry</c>.</summary>
    public const string EfCoreModule = "EfCorePersistence";
}
