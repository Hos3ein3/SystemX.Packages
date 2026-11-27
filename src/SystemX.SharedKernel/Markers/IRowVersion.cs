namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity with a database-generated row version for optimistic concurrency (for example SQL Server <c>rowversion</c>).
/// An entity must use only one of <see cref="IRowVersion"/> or <see cref="IConcurrency"/>.
/// </summary>
public interface IRowVersion
{
    /// <summary>
    /// Gets the database-generated row version bytes.
    /// </summary>
    byte[] RowVersion { get; }
}
