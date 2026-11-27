namespace SystemX.SharedKernel.Messaging;

/// <summary>
/// Processing status of an outbox message.
/// </summary>
public enum OutboxStatus
{
    /// <summary>Waiting to be dispatched.</summary>
    Pending = 0,

    /// <summary>Currently claimed by an outbox processor.</summary>
    Processing = 1,

    /// <summary>Successfully published to the message broker.</summary>
    Processed = 2,

    /// <summary>Failed on the last attempt and eligible for retry.</summary>
    Failed = 3,

    /// <summary>Exceeded maximum retries and moved to dead-letter state.</summary>
    DeadLetter = 4,
}
