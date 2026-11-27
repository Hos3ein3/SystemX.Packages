using System;

namespace SystemX.SharedKernel.Auditing;

/// <summary>
/// Represents a single entity audit log entry.
/// Entities marked with <c>IAuditIgnore</c> are skipped; properties of <c>IPersonalData</c> entities are masked by default.
/// </summary>
public interface IAuditEntry
{
    /// <summary>Gets the unique identifier of this audit entry.</summary>
    Guid Id { get; }

    /// <summary>Gets the logical or CLR type name of the audited entity.</summary>
    string EntityType { get; }

    /// <summary>Gets the string representation of the audited entity's primary key.</summary>
    string EntityId { get; }

    /// <summary>Gets the action performed on the entity.</summary>
    AuditAction Action { get; }

    /// <summary>Gets the serialized previous property values, if applicable.</summary>
    string? OldValues { get; }

    /// <summary>Gets the serialized new property values, if applicable.</summary>
    string? NewValues { get; }

    /// <summary>Gets the identifier of the user who performed the action, if any.</summary>
    string? UserId { get; }

    /// <summary>Gets the tenant identifier associated with the operation, if any.</summary>
    string? TenantId { get; }

    /// <summary>Gets the correlation identifier linking related operations, if any.</summary>
    string? CorrelationId { get; }

    /// <summary>Gets the UTC timestamp when the audited change occurred.</summary>
    DateTimeOffset OccurredOnUtc { get; }
}
