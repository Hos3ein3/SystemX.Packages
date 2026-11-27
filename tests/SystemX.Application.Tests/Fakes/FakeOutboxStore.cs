using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Messaging;

namespace SystemX.Application.Tests.Fakes;

public sealed class FakeOutboxStore : IOutboxStore
{
    public List<IOutboxMessage> Messages { get; } = [];

    public ValueTask AddAsync(IOutboxMessage message, CancellationToken cancellationToken = default)
    {
        Messages.Add(message);
        return ValueTask.CompletedTask;
    }

    public ValueTask<IReadOnlyList<IOutboxMessage>> GetPendingAsync(int batchSize, CancellationToken cancellationToken = default)
        => ValueTask.FromResult<IReadOnlyList<IOutboxMessage>>(Messages);

    public ValueTask MarkProcessedAsync(Guid messageId, DateTimeOffset processedOnUtc, CancellationToken cancellationToken = default)
        => ValueTask.CompletedTask;

    public ValueTask MarkFailedAsync(Guid messageId, string error, DateTimeOffset? nextAttemptOnUtc, CancellationToken cancellationToken = default)
        => ValueTask.CompletedTask;
}
