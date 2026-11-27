namespace SystemX.SharedKernel.Idempotency;

/// <summary>
/// Marker interface for commands that support idempotent execution via an <see cref="IdempotencyKey"/>.
/// Idempotency (client commands) and the inbox (message delivery) work together to prevent duplicate side effects.
/// </summary>
public interface IIdempotentRequest
{
    /// <summary>
    /// Gets the client-supplied idempotency key.
    /// </summary>
    string IdempotencyKey { get; }
}
