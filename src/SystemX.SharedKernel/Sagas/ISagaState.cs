using System;
using System.Diagnostics.CodeAnalysis;
using SystemX.SharedKernel.Domain;

namespace SystemX.SharedKernel.Sagas;

/// <summary>
/// Persistent state contract for a saga / process manager.
/// </summary>
[Experimental("SX0002")]
public interface ISagaState : IHasKey<Guid>
{
    /// <summary>Gets the correlation identifier linking all steps of the saga.</summary>
    string CorrelationId { get; }

    /// <summary>Gets the name or index of the current saga step.</summary>
    string CurrentStep { get; }

    /// <summary>Gets the current saga lifecycle status.</summary>
    SagaStatus Status { get; }

    /// <summary>Gets the UTC timestamp of the last state update.</summary>
    DateTimeOffset UpdatedOnUtc { get; }
}
