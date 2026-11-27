namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Tracks the application-owned domain version of an aggregate (distinct from database <see cref="IRowVersion"/>).
/// </summary>
public interface IVersioned
{
    /// <summary>
    /// Gets the domain version number.
    /// </summary>
    long Version { get; }
}
