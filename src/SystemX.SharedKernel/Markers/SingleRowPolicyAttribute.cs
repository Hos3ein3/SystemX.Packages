using System;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Configures the <see cref="SingleRowPolicy"/> for an <see cref="ISingleRowEntity"/>.
/// </summary>
/// <param name="policy">The policy to apply when a row already exists.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class SingleRowPolicyAttribute(SingleRowPolicy policy) : Attribute
{
    /// <summary>
    /// Gets the configured <see cref="SingleRowPolicy"/>.
    /// </summary>
    public SingleRowPolicy Policy { get; } = policy;
}
