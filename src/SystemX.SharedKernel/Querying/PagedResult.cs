using System;
using System.Collections.Generic;
using System.Linq;

namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Represents a page of items along with pagination metadata.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public record PagedResult<T>
{
    /// <summary>
    /// Gets the items in the current page.
    /// </summary>
    public required IReadOnlyList<T> Items { get; init; }

    /// <summary>
    /// Gets the 1-based current page number.
    /// </summary>
    public required int PageNumber { get; init; }

    /// <summary>
    /// Gets the requested page size.
    /// </summary>
    public required int PageSize { get; init; }

    /// <summary>
    /// Gets the total number of matching items across all pages, or <see langword="null"/> when count was omitted.
    /// </summary>
    public long? TotalCount { get; init; }

    /// <summary>
    /// Gets the total number of pages, or <see langword="null"/> when <see cref="TotalCount"/> is unknown.
    /// </summary>
    public int? TotalPages => TotalCount is null || PageSize <= 0
        ? null
        : (int)Math.Ceiling(TotalCount.Value / (double)PageSize);

    /// <summary>
    /// Gets a value indicating whether a previous page exists.
    /// </summary>
    public bool HasPrevious => PageNumber > 1;

    /// <summary>
    /// Gets a value indicating whether a next page exists.
    /// </summary>
    public bool HasNext => TotalPages is not null && PageNumber < TotalPages.Value;

    /// <summary>
    /// Creates an empty <see cref="PagedResult{T}"/> for the specified page parameters.
    /// </summary>
    public static PagedResult<T> Empty(int pageNumber = 1, int pageSize = PageRequest.DefaultPageSize, long? totalCount = 0)
        => new()
        {
            Items = [],
            PageNumber = Math.Max(1, pageNumber),
            PageSize = Math.Clamp(pageSize, 1, PageRequest.MaxPageSize),
            TotalCount = totalCount,
        };

    /// <summary>
    /// Projects each item in <see cref="Items"/> using <paramref name="mapper"/> while preserving pagination metadata.
    /// </summary>
    public PagedResult<TOut> Map<TOut>(Func<T, TOut> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);
        return new PagedResult<TOut>
        {
            Items = Items.Select(mapper).ToArray(),
            PageNumber = PageNumber,
            PageSize = PageSize,
            TotalCount = TotalCount,
        };
    }
}
