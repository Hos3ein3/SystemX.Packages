using System;
using System.Collections.Generic;
using SystemX.SharedKernel.Events;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Base class for aggregate roots supporting domain event collection and business rule validation.
/// </summary>
/// <typeparam name="TId">The aggregate identifier type.</typeparam>
public abstract class AggregateRoot<TId> : BaseEntity<TId>, IAggregateRoot<TId>
    where TId : notnull, IEquatable<TId>
{
    private readonly List<IDomainEvent> _domainEvents = [];

    /// <summary>
    /// Initializes a new instance of <see cref="AggregateRoot{TId}"/>.
    /// </summary>
    protected AggregateRoot()
    {
    }

    /// <summary>
    /// Initializes a new instance of <see cref="AggregateRoot{TId}"/> with an explicit identifier.
    /// </summary>
    /// <param name="id">The aggregate identifier.</param>
    protected AggregateRoot(TId id)
        : base(id)
    {
    }

    /// <inheritdoc />
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

    /// <summary>
    /// Raises a domain event to be dispatched on commit.
    /// </summary>
    /// <param name="domainEvent">The domain event to add.</param>
    protected void AddDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        _domainEvents.Add(domainEvent);
    }

    /// <summary>
    /// Removes a previously added domain event.
    /// </summary>
    /// <param name="domainEvent">The domain event to remove.</param>
    /// <returns><see langword="true"/> if the event was found and removed; otherwise <see langword="false"/>.</returns>
    protected bool RemoveDomainEvent(IDomainEvent domainEvent)
    {
        ArgumentNullException.ThrowIfNull(domainEvent);
        return _domainEvents.Remove(domainEvent);
    }

    /// <inheritdoc />
    public void ClearDomainEvents() => _domainEvents.Clear();
}
