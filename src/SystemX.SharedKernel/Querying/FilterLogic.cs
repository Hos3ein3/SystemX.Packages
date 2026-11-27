namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Logical combinator for a <see cref="FilterGroup"/>.
/// </summary>
public enum FilterLogic
{
    /// <summary>All predicates in the group must match.</summary>
    And = 0,

    /// <summary>At least one predicate in the group must match.</summary>
    Or = 1,
}
