using System;

namespace SystemX.SharedKernel.Idempotency;

/// <summary>
/// Read-only view of a stored idempotency record.
/// </summary>
public interface IIdempotencyRecord
{
    /// <summary>Gets the unique idempotency key.</summary>
    string Key { get; }

    /// <summary>Gets the logical request name.</summary>
    string RequestName { get; }

    /// <summary>Gets the hash of the request payload used to detect mismatched replays.</summary>
    string RequestHash { get; }

    /// <summary>Gets the current processing status.</summary>
    IdempotencyStatus Status { get; }

    /// <summary>Gets the serialized response payload when <see cref="Status"/> is <see cref="IdempotencyStatus.Completed"/>.</summary>
    string? ResponsePayload { get; }

    /// <summary>Gets the UTC creation timestamp.</summary>
    DateTimeOffset CreatedOnUtc { get; }

    /// <summary>Gets the UTC expiration timestamp.</summary>
    DateTimeOffset ExpiresOnUtc { get; }
}
