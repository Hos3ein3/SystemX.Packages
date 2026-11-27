using System;

namespace SystemX.SharedKernel.Pipeline;

/// <summary>
/// Marker interface for queries whose results can be cached by a caching pipeline behavior.
/// </summary>
public interface ICachedQuery
{
    /// <summary>
    /// Gets the cache key for this query.
    /// </summary>
    string CacheKey { get; }

    /// <summary>
    /// Gets the optional cache duration. When <see langword="null"/>, the cache provider's default applies.
    /// </summary>
    TimeSpan? Duration { get; }
}
