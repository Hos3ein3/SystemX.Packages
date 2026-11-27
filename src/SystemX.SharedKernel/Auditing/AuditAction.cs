namespace SystemX.SharedKernel.Auditing;

/// <summary>
/// Categorizes the entity state change recorded in an <see cref="IAuditEntry"/>.
/// </summary>
public enum AuditAction
{
    /// <summary>Entity was inserted.</summary>
    Added = 0,

    /// <summary>Entity was updated.</summary>
    Modified = 1,

    /// <summary>Entity was deleted (hard or soft).</summary>
    Deleted = 2,

    /// <summary>Soft-deleted entity was restored.</summary>
    Restored = 3,
}
