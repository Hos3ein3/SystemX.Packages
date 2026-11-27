using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Contract for aggregate roots with a strongly typed identifier and domain events.
/// </summary>
/// <typeparam name="TId">The aggregate identifier type.</typeparam>
public interface IAggregateRoot<TId> : IBaseEntity<TId>, IHasDomainEvents
    where TId : notnull, IEquatable<TId>;
