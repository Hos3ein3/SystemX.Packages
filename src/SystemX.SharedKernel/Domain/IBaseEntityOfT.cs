using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Base contract for entities with a strongly typed identifier.
/// </summary>
/// <typeparam name="TId">The identifier type.</typeparam>
public interface IBaseEntity<TId> : IHasKey<TId>
    where TId : notnull, IEquatable<TId>;
