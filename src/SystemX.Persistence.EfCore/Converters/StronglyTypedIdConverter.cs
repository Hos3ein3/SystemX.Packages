using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SystemX.SharedKernel.Domain;

namespace SystemX.Persistence.EfCore.Converters;

/// <summary>
/// Generic EF Core <see cref="ValueConverter{TModel, TProvider}"/> for <see cref="StronglyTypedId{TValue}"/> types.
/// </summary>
public sealed class StronglyTypedIdConverter<TId, TValue> : ValueConverter<TId, TValue>
    where TId : StronglyTypedId<TValue>
    where TValue : notnull, IEquatable<TValue>
{
    /// <summary>
    /// Initializes a new instance of <see cref="StronglyTypedIdConverter{TId, TValue}"/>.
    /// </summary>
    public StronglyTypedIdConverter()
        : base(
            id => id.Value,
            value => (TId)Activator.CreateInstance(typeof(TId), value)!)
    {
    }
}
