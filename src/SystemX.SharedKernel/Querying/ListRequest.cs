using System.Collections.Generic;

namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Storage-neutral list query request combining paging, sorting, filtering, and free-text search.
/// </summary>
public sealed record ListRequest
{
    /// <summary>
    /// Gets the page request (defaults to page 1, size 20).
    /// </summary>
    public PageRequest Page { get; init; } = new();

    /// <summary>
    /// Gets the requested sort descriptors in priority order.
    /// </summary>
    public IReadOnlyList<SortDescriptor> Sorts { get; init; } = [];

    /// <summary>
    /// Gets the optional filter group.
    /// </summary>
    public FilterGroup? Filters { get; init; }

    /// <summary>
    /// Gets the optional free-text search query.
    /// </summary>
    public string? Search { get; init; }
}
