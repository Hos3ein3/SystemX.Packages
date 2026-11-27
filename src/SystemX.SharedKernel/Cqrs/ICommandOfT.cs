namespace SystemX.SharedKernel.Cqrs;

/// <summary>
/// Marker interface for a CQRS command that returns a <see cref="Results.Result{T}"/> of <typeparamref name="TResponse"/>.
/// </summary>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public interface ICommand<TResponse>;
