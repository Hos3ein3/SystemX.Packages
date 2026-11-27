using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Processes pending inbox messages. Implemented by the messaging/infrastructure layer.
/// </summary>
public interface IInboxProcessor
{
    /// <summary>
    /// Processes pending inbox messages and returns the number of messages processed.
    /// </summary>
    ValueTask<int> ProcessPendingAsync(CancellationToken cancellationToken = default);
}
