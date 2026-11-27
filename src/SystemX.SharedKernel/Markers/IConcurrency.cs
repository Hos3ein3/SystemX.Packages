namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity with an ETag or version string concurrency token (typically for NoSQL stores).
/// An entity must use only one of <see cref="IRowVersion"/> or <see cref="IConcurrency"/>.
/// </summary>
public interface IConcurrency
{
    /// <summary>
    /// Gets the optimistic concurrency token.
    /// </summary>
    string ConcurrencyToken { get; }
}
