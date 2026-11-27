namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity as owned by a specific entity or principal, separate from tenant and creator.
/// </summary>
/// <typeparam name="TOwnerId">The owner identifier type.</typeparam>
public interface IOwnedBy<out TOwnerId>
    where TOwnerId : notnull
{
    /// <summary>
    /// Gets the identifier of the owning entity or principal.
    /// </summary>
    TOwnerId OwnerId { get; }
}
