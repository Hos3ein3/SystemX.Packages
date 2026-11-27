using System.Collections.Generic;

namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Extends <see cref="PagedResult{T}"/> with applied sorts, filters, search text, and column metadata.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed record ListResult<T> : PagedResult<T>
{
    /// <summary>
    /// Gets the sorts applied to produce this result.
    /// </summary>
    public IReadOnlyList<SortDescriptor> Sorts { get; init; } = [];

    /// <summary>
    /// Gets the filters applied to produce this result.
    /// </summary>
    public FilterGroup? Filters { get; init; }

    /// <summary>
    /// Gets the search text applied to produce this result.
    /// </summary>
    public string? Search { get; init; }

    /// <summary>
    /// Gets column metadata describing sortable/filterable fields.
    /// </summary>
    public IReadOnlyList<ColumnInfo> Columns { get; init; } = [];
}
