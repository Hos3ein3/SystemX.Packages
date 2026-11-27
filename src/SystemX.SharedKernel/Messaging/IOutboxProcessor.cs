using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Processes pending outbox messages and publishes them to the message broker. Implemented by the messaging/infrastructure layer.
/// </summary>
public interface IOutboxProcessor
{
    /// <summary>
    /// Processes a batch of pending outbox messages and returns the number of messages processed.
    /// </summary>
    ValueTask<int> ProcessPendingAsync(CancellationToken cancellationToken = default);
}
