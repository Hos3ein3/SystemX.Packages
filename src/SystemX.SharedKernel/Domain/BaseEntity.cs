using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Non-generic shortcut for <see cref="BaseEntity{TId}"/> using <see cref="Guid"/> as the identifier type.
/// </summary>
public abstract class BaseEntity : BaseEntity<Guid>, IBaseEntity
{
    /// <summary>
    /// Initializes a new instance of <see cref="BaseEntity"/>.
    /// </summary>
    protected BaseEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="BaseEntity"/> with an explicit identifier.
    /// </summary>
    /// <param name="id">The entity identifier.</param>
    protected BaseEntity(Guid id)
        : base(id)
    {
    }
}
