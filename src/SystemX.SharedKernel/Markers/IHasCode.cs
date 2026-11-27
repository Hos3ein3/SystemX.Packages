namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Exposes a unique or human-readable code on an entity.
/// </summary>
public interface IHasCode
{
    /// <summary>
    /// Gets the entity code.
    /// </summary>
    string Code { get; }
}
