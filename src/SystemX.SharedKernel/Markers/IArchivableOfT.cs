using System;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity as archivable: finished data that remains readable but is kept out of normal lists.
/// </summary>
/// <typeparam name="TUserId">The type of the user identifier.</typeparam>
public interface IArchivable<TUserId>
{
    /// <summary>
    /// Gets a value indicating whether the entity is archived.
    /// </summary>
    bool IsArchived { get; }

    /// <summary>
    /// Gets the UTC timestamp when the entity was archived, if any.
    /// </summary>
    DateTimeOffset? ArchivedOnUtc { get; }

    /// <summary>
    /// Gets the identifier of the user who archived the entity, if any.
    /// </summary>
    TUserId? ArchivedBy { get; }
}
