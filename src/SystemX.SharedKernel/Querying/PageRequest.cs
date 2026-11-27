using System;

namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Represents a 1-based page request with clamped <see cref="PageNumber"/> (min 1) and <see cref="PageSize"/> (1..100, default 20).
/// </summary>
public sealed record PageRequest
{
    /// <summary>
    /// Default page size (20).
    /// </summary>
    public const int DefaultPageSize = 20;

    /// <summary>
    /// Maximum allowed page size (100).
    /// </summary>
    public const int MaxPageSize = 100;

    private readonly int _pageNumber = 1;
    private readonly int _pageSize = DefaultPageSize;

    /// <summary>
    /// Initializes a new <see cref="PageRequest"/> with default values (page 1, size 20).
    /// </summary>
    public PageRequest()
    {
    }

    /// <summary>
    /// Initializes a new <see cref="PageRequest"/> with clamped page number and size.
    /// </summary>
    public PageRequest(int pageNumber, int pageSize = DefaultPageSize)
    {
        PageNumber = pageNumber;
        PageSize = pageSize;
    }

    /// <summary>
    /// Gets or initializes the 1-based page number (clamped to at least 1).
    /// </summary>
    public int PageNumber
    {
        get => _pageNumber;
        init => _pageNumber = Math.Max(1, value);
    }

    /// <summary>
    /// Gets or initializes the page size (clamped between 1 and <see cref="MaxPageSize"/>).
    /// </summary>
    public int PageSize
    {
        get => _pageSize;
        init => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }

    /// <summary>
    /// Gets the zero-based number of items to skip.
    /// </summary>
    public int Skip => (PageNumber - 1) * PageSize;
}
