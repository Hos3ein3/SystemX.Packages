namespace SystemX.SharedKernel.Querying;

/// <summary>
/// Supported filter comparison operators.
/// </summary>
public enum FilterOperator
{
    /// <summary>Equality comparison (<c>==</c>).</summary>
    Equals = 0,

    /// <summary>Inequality comparison (<c>!=</c>).</summary>
    NotEquals = 1,

    /// <summary>Substring containment for string fields.</summary>
    Contains = 2,

    /// <summary>Prefix match for string fields.</summary>
    StartsWith = 3,

    /// <summary>Suffix match for string fields.</summary>
    EndsWith = 4,

    /// <summary>Greater-than comparison (<c>&gt;</c>).</summary>
    GreaterThan = 5,

    /// <summary>Greater-than-or-equal comparison (<c>&gt;=</c>).</summary>
    GreaterThanOrEqual = 6,

    /// <summary>Less-than comparison (<c>&lt;</c>).</summary>
    LessThan = 7,

    /// <summary>Less-than-or-equal comparison (<c>&lt;=</c>).</summary>
    LessThanOrEqual = 8,

    /// <summary>Inclusive range check between <c>Value</c> and <c>SecondValue</c>.</summary>
    Between = 9,

    /// <summary>Membership check against a collection of values.</summary>
    In = 10,

    /// <summary>Null check (<c>== null</c>).</summary>
    IsNull = 11,

    /// <summary>Non-null check (<c>!= null</c>).</summary>
    IsNotNull = 12,
}
