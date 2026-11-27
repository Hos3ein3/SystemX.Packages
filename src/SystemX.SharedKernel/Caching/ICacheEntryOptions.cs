using System;
using System.Collections.Generic;

namespace SystemX.SharedKernel.Caching;

/// <summary>
/// Expiration and invalidation tag options for a cache entry.
/// </summary>
public interface ICacheEntryOptions
{
    /// <summary>
    /// Gets the absolute expiration duration relative to now, if any.
    /// </summary>
    TimeSpan? AbsoluteExpirationRelativeToNow { get; }

    /// <summary>
    /// Gets the sliding expiration window, if any.
    /// </summary>
    TimeSpan? SlidingExpiration { get; }

    /// <summary>
    /// Gets the optional invalidation tags associated with the cache entry.
    /// </summary>
    IReadOnlyCollection<string> Tags { get; }
}
