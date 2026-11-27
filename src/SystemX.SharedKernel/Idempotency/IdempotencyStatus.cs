namespace SystemX.SharedKernel.Idempotency;

/// <summary>
/// Processing state of an idempotent request record.
/// </summary>
public enum IdempotencyStatus
{
    /// <summary>The request is currently executing; concurrent duplicates with the same key must return a Conflict.</summary>
    InProgress = 0,

    /// <summary>The request completed; subsequent calls with the same key and hash return the saved response.</summary>
    Completed = 1,

    /// <summary>The request failed.</summary>
    Failed = 2,
}
