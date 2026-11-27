using System;
using System.Linq;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Extension methods for <see cref="ILocalized{TTranslation}"/>.
/// </summary>
public static class LocalizedExtensions
{
    /// <summary>
    /// Finds the translation matching <paramref name="culture"/> (case-insensitive),
    /// falling back to <paramref name="fallbackCulture"/> or the first available translation.
    /// </summary>
    public static TTranslation? GetTranslation<TTranslation>(
        this ILocalized<TTranslation> localized,
        string culture,
        string? fallbackCulture = null)
        where TTranslation : class, ITranslation
    {
        ArgumentNullException.ThrowIfNull(localized);
        ArgumentException.ThrowIfNullOrWhiteSpace(culture);

        TTranslation? exact = localized.Translations.FirstOrDefault(
            t => string.Equals(t.Culture, culture, StringComparison.OrdinalIgnoreCase));
        if (exact is not null)
        {
            return exact;
        }

        // Try neutral language prefix (e.g. "en-US" -> "en")
        int dashIndex = culture.IndexOf('-');
        if (dashIndex > 0)
        {
            string neutral = culture[..dashIndex];
            TTranslation? neutralMatch = localized.Translations.FirstOrDefault(
                t => string.Equals(t.Culture, neutral, StringComparison.OrdinalIgnoreCase));
            if (neutralMatch is not null)
            {
                return neutralMatch;
            }
        }

        if (!string.IsNullOrWhiteSpace(fallbackCulture))
        {
            TTranslation? fallback = localized.Translations.FirstOrDefault(
                t => string.Equals(t.Culture, fallbackCulture, StringComparison.OrdinalIgnoreCase));
            if (fallback is not null)
            {
                return fallback;
            }
        }

        return localized.Translations.FirstOrDefault();
    }
}
