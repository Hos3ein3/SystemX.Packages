namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Describes a single field filter predicate.
/// </summary>
public sealed record FilterDescriptor
{
    /// <summary>
    /// Gets the public field name to filter on.
    /// </summary>
    public required string Field { get; init; }

    /// <summary>
    /// Gets the comparison operator.
    /// </summary>
    public required FilterOperator Operator { get; init; }

    /// <summary>
    /// Gets the primary comparison value (or collection for <see cref="FilterOperator.In"/>).
    /// </summary>
    public object? Value { get; init; }

    /// <summary>
    /// Gets the upper bound value for <see cref="FilterOperator.Between"/>.
    /// </summary>
    public object? SecondValue { get; init; }
}
