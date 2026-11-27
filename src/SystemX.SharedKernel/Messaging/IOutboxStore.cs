using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Persistence contract for the transactional outbox. Implemented by the persistence layer.
/// </summary>
public interface IOutboxStore
{
    /// <summary>
    /// Stages an outbox message for persistence within the current transaction.
    /// </summary>
    ValueTask AddAsync(IOutboxMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Retrieves up to <paramref name="batchSize"/> pending outbox messages ready for dispatch.
    /// </summary>
    ValueTask<IReadOnlyList<IOutboxMessage>> GetPendingAsync(int batchSize, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an outbox message as processed at <paramref name="processedOnUtc"/>.
    /// </summary>
    ValueTask MarkProcessedAsync(Guid messageId, DateTimeOffset processedOnUtc, CancellationToken cancellationToken = default);

    /// <summary>
    /// Records a dispatch failure for an outbox message and schedules the next retry (or dead-letter).
    /// </summary>
    ValueTask MarkFailedAsync(
        Guid messageId,
        string error,
        DateTimeOffset? nextAttemptOnUtc,
        CancellationToken cancellationToken = default);
}
