using System;
using System.Collections.Generic;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Extension methods for <see cref="IOwnedBy{TOwnerId}"/>.
/// </summary>
public static class OwnedByExtensions
{
    /// <summary>
    /// Determines whether the entity is owned by <paramref name="ownerId"/>.
    /// </summary>
    public static bool IsOwnedBy<TOwnerId>(this IOwnedBy<TOwnerId> entity, TOwnerId ownerId)
        where TOwnerId : notnull
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(ownerId);
        return EqualityComparer<TOwnerId>.Default.Equals(entity.OwnerId, ownerId);
    }
}
