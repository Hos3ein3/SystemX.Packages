using System;
using System.Collections.Generic;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Base class for domain entities with identity-based equality.
/// </summary>
/// <typeparam name="TId">The entity identifier type.</typeparam>
public abstract class BaseEntity<TId> : IBaseEntity<TId>, IEquatable<BaseEntity<TId>>
    where TId : notnull, IEquatable<TId>
{
    /// <summary>
    /// Initializes a new instance of <see cref="BaseEntity{TId}"/>.
    /// </summary>
    protected BaseEntity()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="BaseEntity{TId}"/> with an explicit identifier.
    /// </summary>
    /// <param name="id">The entity identifier.</param>
    protected BaseEntity(TId id)
    {
        Id = id;
    }

    /// <inheritdoc />
    public TId Id { get; protected init; } = default!;

    /// <summary>
    /// Returns <see langword="true"/> when the entity has not yet been assigned a non-default identifier.
    /// </summary>
    public bool IsTransient() => Id is null || EqualityComparer<TId>.Default.Equals(Id, default!);

    /// <summary>
    /// Validates an <see cref="IBusinessRule"/> and throws <see cref="BusinessRuleValidationException"/> if broken.
    /// </summary>
    /// <param name="rule">The rule to check.</param>
    protected static void CheckRule(IBusinessRule rule)
    {
        ArgumentNullException.ThrowIfNull(rule);
        if (rule.IsBroken())
        {
            throw new BusinessRuleValidationException(rule);
        }
    }

    /// <inheritdoc />
    public bool Equals(BaseEntity<TId>? other)
    {
        if (other is null)
        {
            return false;
        }

        if (ReferenceEquals(this, other))
        {
            return true;
        }

        if (GetType() != other.GetType())
        {
            return false;
        }

        if (IsTransient() || other.IsTransient())
        {
            return false;
        }

        return EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is BaseEntity<TId> entity && Equals(entity);

    /// <inheritdoc />
    public override int GetHashCode()
    {
        if (IsTransient())
        {
            return base.GetHashCode();
        }

        return HashCode.Combine(GetType(), Id);
    }

    /// <summary>
    /// Compares two entities for identity equality.
    /// </summary>
    public static bool operator ==(BaseEntity<TId>? left, BaseEntity<TId>? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Compares two entities for identity inequality.
    /// </summary>
    public static bool operator !=(BaseEntity<TId>? left, BaseEntity<TId>? right) => !(left == right);
}
