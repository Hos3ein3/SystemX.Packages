using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using SystemX.SharedKernel.Domain;

namespace SystemX.Persistence.EfCore.Converters;

/// <summary>
/// Generic EF Core <see cref="ValueComparer{T}"/> for <see cref="StronglyTypedId{TValue}"/> types.
/// </summary>
public sealed class StronglyTypedIdComparer<TId, TValue> : ValueComparer<TId>
    where TId : StronglyTypedId<TValue>
    where TValue : notnull, IEquatable<TValue>
{
    /// <summary>
    /// Initializes a new instance of <see cref="StronglyTypedIdComparer{TId, TValue}"/>.
    /// </summary>
    public StronglyTypedIdComparer()
        : base(
            (a, b) => ReferenceEquals(a, b) || (a != null && b != null && EqualityComparer<TValue>.Default.Equals(a.Value, b.Value)),
            id => id.Value.GetHashCode(),
            id => (TId)Activator.CreateInstance(typeof(TId), id.Value)!)
    {
    }
}
