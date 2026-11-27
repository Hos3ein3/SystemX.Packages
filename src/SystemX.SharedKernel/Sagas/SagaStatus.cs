using System.Diagnostics.CodeAnalysis;

namespace SystemX.SharedKernel.Sagas;

/// <summary>
/// Lifecycle status of a long-running saga / process manager.
/// </summary>
[Experimental("SX0002")]
public enum SagaStatus
{
    /// <summary>Saga has been created but not yet started.</summary>
    NotStarted = 0,

    /// <summary>Saga is actively executing steps.</summary>
    Running = 1,

    /// <summary>Saga completed all steps successfully.</summary>
    Completed = 2,

    /// <summary>Saga encountered a failure and is executing compensating actions.</summary>
    Compensating = 3,

    /// <summary>Saga finished compensating after a failure.</summary>
    Compensated = 4,

    /// <summary>Saga failed and could not complete or compensate.</summary>
    Failed = 5,
}
