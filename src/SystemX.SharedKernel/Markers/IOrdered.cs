namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Exposes an explicit sort order on an entity.
/// </summary>
public interface IOrdered
{
    /// <summary>
    /// Gets the sort order value (lower values sort first).
    /// </summary>
    int SortOrder { get; }
}
