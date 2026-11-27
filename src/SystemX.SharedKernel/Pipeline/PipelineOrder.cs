namespace SystemX.SharedKernel.Pipeline;

/// <summary>
/// Standard execution order constants for <see cref="IPipelineBehavior{TRequest, TResponse}"/> implementations.
/// </summary>
public static class PipelineOrder
{
    /// <summary>
    /// Outermost logging behavior order.
    /// </summary>
    public const int Logging = 100;

    /// <summary>
    /// Request validation behavior order.
    /// </summary>
    public const int Validation = 200;

    /// <summary>
    /// Idempotency behavior order.
    /// </summary>
    public const int Idempotency = 300;

    /// <summary>
    /// Innermost transaction / unit-of-work behavior order.
    /// </summary>
    public const int Transaction = 400;
}
