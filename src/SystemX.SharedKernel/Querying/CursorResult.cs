using System.Collections.Generic;

namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Represents a cursor-paginated slice of items.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
/// <param name="Items">The items in this slice.</param>
/// <param name="NextCursor">The cursor to fetch the next slice, or <see langword="null"/> if no more items exist.</param>
/// <param name="HasMore">Whether additional items exist beyond this slice.</param>
public sealed record CursorResult<T>(
    IReadOnlyList<T> Items,
    string? NextCursor,
    bool HasMore);
