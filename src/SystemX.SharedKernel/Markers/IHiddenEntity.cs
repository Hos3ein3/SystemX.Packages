namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity whose rows exist and are active, but can be hidden from normal users and visible only to privileged callers.
/// </summary>
public interface IHiddenEntity
{
    /// <summary>
    /// Gets a value indicating whether the entity is hidden from normal users.
    /// </summary>
    bool IsHidden { get; }
}
