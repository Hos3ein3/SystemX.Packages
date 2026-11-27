namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Marker interface for strongly typed identifiers wrapping an underlying primitive value.
/// </summary>
/// <typeparam name="TValue">The underlying primitive value type.</typeparam>
public interface IStronglyTypedId<out TValue>
    where TValue : notnull
{
    /// <summary>
    /// Gets the underlying primitive value of this identifier.
    /// </summary>
    TValue Value { get; }
}
