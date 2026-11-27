using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Non-generic shortcut for <see cref="AggregateRoot{TId}"/> using <see cref="Guid"/> as the identifier type.
/// </summary>
public abstract class AggregateRoot : AggregateRoot<Guid>, IAggregateRoot
{
    /// <summary>
    /// Initializes a new instance of <see cref="AggregateRoot"/>.
    /// </summary>
    protected AggregateRoot()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="AggregateRoot"/> with an explicit identifier.
    /// </summary>
    /// <param name="id">The aggregate identifier.</param>
    protected AggregateRoot(Guid id)
        : base(id)
    {
    }
}
