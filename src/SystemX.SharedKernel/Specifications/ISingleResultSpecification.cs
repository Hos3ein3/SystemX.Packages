namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Marker interface for specifications expected to return at most one result.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public interface ISingleResultSpecification<T> : ISpecification<T>;
