namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Marker interface for domain factories constructing <typeparamref name="T"/>, used for assembly scanning.
/// </summary>
/// <typeparam name="T">The type created by the factory.</typeparam>
public interface IFactory<T>;
