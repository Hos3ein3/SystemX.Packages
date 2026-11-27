using System;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Extension methods for <see cref="IExpirable"/>.
/// </summary>
public static class ExpirableExtensions
{
    /// <summary>
    /// Determines whether this entity has expired according to <paramref name="clock"/>.
    /// </summary>
    /// <param name="entity">The expirable entity.</param>
    /// <param name="clock">The clock used to evaluate the current UTC time.</param>
    public static bool IsExpired(this IExpirable entity, IClock clock)
    {
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(clock);
        return entity.ExpiresOnUtc.HasValue && entity.ExpiresOnUtc.Value <= clock.UtcNow;
    }
}
