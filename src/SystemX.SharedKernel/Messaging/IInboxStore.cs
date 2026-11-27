using System;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Persistence contract for the transactional inbox. Implemented by the persistence layer.
/// </summary>
public interface IInboxStore
{
    /// <summary>
    /// Determines whether <paramref name="messageId"/> has already been processed by <paramref name="handler"/>.
    /// </summary>
    ValueTask<bool> HasProcessedAsync(Guid messageId, string handler, CancellationToken cancellationToken = default);

    /// <summary>
    /// Records an incoming message in the inbox.
    /// </summary>
    ValueTask AddAsync(IInboxMessage message, CancellationToken cancellationToken = default);

    /// <summary>
    /// Marks an inbox message as processed at <paramref name="processedOnUtc"/>.
    /// </summary>
    ValueTask MarkProcessedAsync(
        Guid messageId,
        string handler,
        DateTimeOffset processedOnUtc,
        string? error = null,
        CancellationToken cancellationToken = default);
}
