namespace SystemX.Persistence.Errors;

/// <summary>
/// Well-known persistence error codes following the <c>Area.Reason</c> convention.
/// </summary>
public static class PersistenceErrors
{
    /// <summary>Error code for optimistic concurrency conflicts.</summary>
    public const string ConcurrencyConflict = "Persistence.ConcurrencyConflict";

    /// <summary>Error code for unique constraint violations.</summary>
    public const string UniqueConstraintViolation = "Persistence.UniqueConstraintViolation";

    /// <summary>Error code for foreign key constraint violations.</summary>
    public const string ForeignKeyViolation = "Persistence.ForeignKeyViolation";

    /// <summary>Error code for database deadlocks.</summary>
    public const string Deadlock = "Persistence.Deadlock";

    /// <summary>Error code for database command timeouts.</summary>
    public const string Timeout = "Persistence.Timeout";

    /// <summary>Error code for transient persistence failures.</summary>
    public const string TransientFailure = "Persistence.TransientFailure";

    /// <summary>Error code for cross-tenant write violations.</summary>
    public const string TenantMismatch = "Persistence.TenantMismatch";
}
