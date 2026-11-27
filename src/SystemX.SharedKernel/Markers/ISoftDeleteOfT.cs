using System;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity as supporting soft deletion with a typed user identifier.
/// </summary>
/// <typeparam name="TUserId">The type of the user identifier.</typeparam>
public interface ISoftDelete<TUserId>
{
    /// <summary>
    /// Gets a value indicating whether the entity has been soft-deleted.
    /// </summary>
    bool IsDeleted { get; }

    /// <summary>
    /// Gets the UTC timestamp when the entity was soft-deleted, if any.
    /// </summary>
    DateTimeOffset? DeletedOnUtc { get; }

    /// <summary>
    /// Gets the identifier of the user who soft-deleted the entity, if any.
    /// </summary>
    TUserId? DeletedBy { get; }
}
