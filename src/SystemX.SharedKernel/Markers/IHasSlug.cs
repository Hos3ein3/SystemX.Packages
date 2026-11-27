namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Exposes a URL-friendly slug on an entity.
/// </summary>
public interface IHasSlug
{
    /// <summary>
    /// Gets the URL slug.
    /// </summary>
    string Slug { get; }
}
