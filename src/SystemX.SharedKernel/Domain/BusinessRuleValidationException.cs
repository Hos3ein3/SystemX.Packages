using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Exception thrown when an <see cref="IBusinessRule"/> is violated.
/// </summary>
public sealed class BusinessRuleValidationException : BaseDomainException
{
    /// <summary>
    /// Gets the violated <see cref="IBusinessRule"/>.
    /// </summary>
    public IBusinessRule BrokenRule { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="BusinessRuleValidationException"/>.
    /// </summary>
    /// <param name="brokenRule">The rule that was broken.</param>
    public BusinessRuleValidationException(IBusinessRule brokenRule)
        : base(
            (brokenRule ?? throw new ArgumentNullException(nameof(brokenRule))).Message,
            brokenRule.Code)
    {
        BrokenRule = brokenRule;
    }
}
