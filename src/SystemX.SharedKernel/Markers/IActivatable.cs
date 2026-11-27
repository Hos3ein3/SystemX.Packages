namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity as supporting activation/deactivation.
/// </summary>
public interface IActivatable
{
    /// <summary>
    /// Gets a value indicating whether the entity is currently active.
    /// </summary>
    bool IsActive { get; }
}
