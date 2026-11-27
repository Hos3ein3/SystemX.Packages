using System;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity with an optional UTC expiration timestamp.
/// </summary>
public interface IExpirable
{
    /// <summary>
    /// Gets the UTC timestamp after which the entity is considered expired, or <see langword="null"/> if it does not expire.
    /// </summary>
    DateTimeOffset? ExpiresOnUtc { get; }
}
