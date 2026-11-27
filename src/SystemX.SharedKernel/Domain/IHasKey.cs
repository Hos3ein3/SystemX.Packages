namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Exposes the primary identifier of an entity.
/// </summary>
/// <typeparam name="TId">The identifier type.</typeparam>
public interface IHasKey<out TId>
{
    /// <summary>
    /// Gets the entity identifier.
    /// </summary>
    TId Id { get; }
}
