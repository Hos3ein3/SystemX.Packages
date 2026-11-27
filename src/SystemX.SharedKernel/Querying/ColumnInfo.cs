namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Describes metadata for a displayable/queryable column in a <see cref="ListResult{T}"/>.
/// </summary>
/// <param name="Field">The public field name.</param>
/// <param name="Title">The human-readable column title.</param>
/// <param name="IsSortable">Whether the column supports sorting.</param>
/// <param name="IsFilterable">Whether the column supports filtering.</param>
/// <param name="DataType">The logical data type name (for example <c>string</c>, <c>number</c>, <c>date</c>).</param>
/// <param name="CurrentSortDirection">The active sort direction on this column, if any.</param>
public sealed record ColumnInfo(
    string Field,
    string Title,
    bool IsSortable,
    bool IsFilterable,
    string DataType,
    SortDirection? CurrentSortDirection = null);
