using System.Threading.Tasks;

namespace SystemX.SharedKernel.Pipeline;

/// <summary>
/// Represents the next step in a request handling pipeline.
/// </summary>
/// <typeparam name="TResponse">The response type.</typeparam>
public delegate ValueTask<TResponse> RequestHandlerDelegate<TResponse>();
