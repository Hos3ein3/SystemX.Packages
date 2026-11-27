using System;
using SystemX.SharedKernel.Domain;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Transactional inbox message contract for idempotent consumer deduplication.
/// Persistence implementations must enforce a unique constraint on (<see cref="MessageId"/>, <see cref="Handler"/>).
/// </summary>
/// <typeparam name="TId">The inbox record identifier type.</typeparam>
public interface IInboxMessage<TId> : IHasKey<TId>
{
    /// <summary>Gets the incoming message/event identifier.</summary>
    Guid MessageId { get; }

    /// <summary>Gets the logical or CLR type name of the incoming message.</summary>
    string Type { get; }

    /// <summary>Gets the serialized message payload.</summary>
    string Payload { get; }

    /// <summary>Gets the handler name or identifier that processes this message.</summary>
    string Handler { get; }

    /// <summary>Gets the UTC timestamp when the message was received.</summary>
    DateTimeOffset ReceivedOnUtc { get; }

    /// <summary>Gets the UTC timestamp when the message was processed, if any.</summary>
    DateTimeOffset? ProcessedOnUtc { get; }

    /// <summary>Gets the error message if processing failed, if any.</summary>
    string? Error { get; }
}
