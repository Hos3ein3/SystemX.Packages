using System;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Tracks last modification timestamp and modifier identity with a typed user identifier.
/// </summary>
/// <typeparam name="TUserId">The type of the user identifier.</typeparam>
public interface IModifyAudit<TUserId>
{
    /// <summary>
    /// Gets the UTC timestamp when the entity was last modified, if any.
    /// </summary>
    DateTimeOffset? ModifiedOnUtc { get; }

    /// <summary>
    /// Gets the identifier of the user or system principal that last modified the entity, if any.
    /// </summary>
    TUserId? ModifiedBy { get; }
}
