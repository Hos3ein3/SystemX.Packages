namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Represents a domain invariant or business rule that can be checked before mutating state.
/// </summary>
public interface IBusinessRule
{
    /// <summary>
    /// Gets a value indicating whether this rule is currently violated.
    /// </summary>
    bool IsBroken();

    /// <summary>
    /// Gets the machine-readable code identifying this rule.
    /// </summary>
    string Code { get; }

    /// <summary>
    /// Gets the human-readable error message when this rule is broken.
    /// </summary>
    string Message { get; }
}
