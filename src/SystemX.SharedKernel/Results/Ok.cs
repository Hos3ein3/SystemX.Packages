namespace SystemX.SharedKernel.Results;

/// <summary>
/// Represents a successful outcome with no value.
/// </summary>
public readonly record struct Ok
{
    /// <summary>
    /// Singleton <see cref="Ok"/> value.
    /// </summary>
    public static readonly Ok Value = default;
}
