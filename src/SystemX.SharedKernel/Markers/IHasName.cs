namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Exposes a display name on an entity.
/// </summary>
public interface IHasName
{
    /// <summary>
    /// Gets the entity name.
    /// </summary>
    string Name { get; }
}
