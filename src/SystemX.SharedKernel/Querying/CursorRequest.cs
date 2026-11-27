using System;

namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Cursor-based pagination request (suitable for NoSQL or keyset pagination).
/// </summary>
public sealed record CursorRequest
{
    private readonly int _pageSize = PageRequest.DefaultPageSize;

    /// <summary>
    /// Initializes a new <see cref="CursorRequest"/>.
    /// </summary>
    public CursorRequest()
    {
    }

    /// <summary>
    /// Initializes a new <see cref="CursorRequest"/> with a cursor and clamped page size.
    /// </summary>
    public CursorRequest(string? cursor, int pageSize = PageRequest.DefaultPageSize)
    {
        Cursor = cursor;
        PageSize = pageSize;
    }

    /// <summary>
    /// Gets the opaque continuation cursor from the previous page, or <see langword="null"/> for the first page.
    /// </summary>
    public string? Cursor { get; init; }

    /// <summary>
    /// Gets the page size (clamped between 1 and <see cref="PageRequest.MaxPageSize"/>).
    /// </summary>
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = Math.Clamp(value, 1, PageRequest.MaxPageSize);
    }
}
