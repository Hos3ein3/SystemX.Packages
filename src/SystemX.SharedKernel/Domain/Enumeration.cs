namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Smart enumeration base class using <see cref="int"/> as the identifier type.
/// </summary>
/// <typeparam name="TSelf">The concrete enumeration type.</typeparam>
public abstract class Enumeration<TSelf> : Enumeration<TSelf, int>
    where TSelf : Enumeration<TSelf>
{
    /// <summary>
    /// Initializes a new enumeration member.
    /// </summary>
    /// <param name="id">The unique integer identifier.</param>
    /// <param name="name">The canonical name.</param>
    /// <param name="display">Optional human-friendly display label.</param>
    /// <param name="description">Optional longer description.</param>
    protected Enumeration(int id, string name, string? display = null, string? description = null)
        : base(id, name, display, description)
    {
    }
}
