namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Describes a single sort field and direction.
/// </summary>
public sealed record SortDescriptor
{
    /// <summary>
    /// Gets the public field name to sort by.
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// Gets the sort direction (defaults to <see cref="SortDirection.Ascending"/>).
    /// </summary>
    public SortDirection Direction { get; init; } = SortDirection.Ascending;
}
