namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Policy controlling how the persistence layer handles a new insert on an <see cref="ISingleRowEntity"/> when a row already exists.
/// </summary>
public enum SingleRowPolicy
{
    /// <summary>
    /// Silently ignore the new insert when a row already exists (default).
    /// </summary>
    IgnoreNew = 0,

    /// <summary>
    /// Throw an exception when attempting to insert a second row.
    /// </summary>
    ThrowOnNew = 1,
}
