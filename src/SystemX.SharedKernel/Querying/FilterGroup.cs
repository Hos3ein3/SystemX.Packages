using System.Collections.Generic;

namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Represents a recursive boolean group of <see cref="FilterDescriptor"/> items and nested <see cref="FilterGroup"/> items.
/// </summary>
public sealed record FilterGroup
{
    /// <summary>
    /// Gets the logical combinator (<see cref="FilterLogic.And"/> or <see cref="FilterLogic.Or"/>).
    /// </summary>
    public FilterLogic Logic { get; init; } = FilterLogic.And;

    /// <summary>
    /// Gets the filter descriptors in this group.
    /// </summary>
    public IReadOnlyList<FilterDescriptor> Filters { get; init; } = [];

    /// <summary>
    /// Gets the nested filter groups.
    /// </summary>
    public IReadOnlyList<FilterGroup> Groups { get; init; } = [];
}
