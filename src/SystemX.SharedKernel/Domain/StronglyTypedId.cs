using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Base record for strongly typed entity identifiers wrapping an underlying value of type <typeparamref name="TValue"/>.
/// </summary>
/// <typeparam name="TValue">The underlying primitive identifier type.</typeparam>
/// <param name="Value">The underlying value.</param>
public abstract record StronglyTypedId<TValue>(TValue Value) : IStronglyTypedId<TValue>
    where TValue : notnull, IEquatable<TValue>
{
    /// <summary>
    /// Returns the string representation of the underlying value.
    /// </summary>
    public sealed override string ToString() => Value.ToString() ?? string.Empty;
}
