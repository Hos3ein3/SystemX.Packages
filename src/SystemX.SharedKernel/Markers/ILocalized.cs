using System.Collections.Generic;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity as having localized translations.
/// </summary>
/// <typeparam name="TTranslation">The translation type implementing <see cref="ITranslation"/>.</typeparam>
public interface ILocalized<out TTranslation>
    where TTranslation : ITranslation
{
    /// <summary>
    /// Gets the collection of available translations.
    /// </summary>
    IReadOnlyCollection<TTranslation> Translations { get; }
}
