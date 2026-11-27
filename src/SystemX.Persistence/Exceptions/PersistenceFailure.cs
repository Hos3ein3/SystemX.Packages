namespace SystemX.Persistence.Exceptions;

/// <summary>
/// Provider-neutral classification of persistence exceptions.
/// </summary>
public enum PersistenceFailure
{
    /// <summary>Unrecognized or non-classifiable persistence exception.</summary>
    Unknown = 0,

    /// <summary>Optimistic concurrency token or rowversion conflict.</summary>
    Concurrency = 1,

    /// <summary>Unique index or primary key constraint violation.</summary>
    UniqueConstraint = 2,

    /// <summary>Foreign key reference constraint violation.</summary>
    ForeignKey = 3,

    /// <summary>Database deadlock.</summary>
    Deadlock = 4,

    /// <summary>Database command or connection timeout.</summary>
    Timeout = 5,

    /// <summary>Other transient infrastructure failure eligible for retry.</summary>
    Transient = 6,
}
