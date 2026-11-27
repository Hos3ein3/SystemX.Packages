namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Represents a culture-specific translation record for an <see cref="ILocalized{TTranslation}"/> entity.
/// </summary>
public interface ITranslation
{
    /// <summary>
    /// Gets the BCP-47 culture code (for example <c>en-US</c> or <c>de</c>).
    /// </summary>
    string Culture { get; }
}
