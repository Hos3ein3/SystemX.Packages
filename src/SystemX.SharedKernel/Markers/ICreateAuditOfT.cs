using System;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Tracks creation timestamp and creator identity with a typed user identifier.
/// </summary>
/// <typeparam name="TUserId">The type of the user identifier.</typeparam>
public interface ICreateAudit<TUserId>
{
    /// <summary>
    /// Gets the UTC timestamp when the entity was created.
    /// </summary>
    DateTimeOffset CreatedOnUtc { get; }

    /// <summary>
    /// Gets the identifier of the user or system principal that created the entity.
    /// </summary>
    TUserId? CreatedBy { get; }
}
