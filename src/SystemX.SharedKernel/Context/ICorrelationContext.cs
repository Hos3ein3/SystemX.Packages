using System;

namespace SystemX.SharedKernel.Context;

/// <summary>
/// Provides access to correlation, causation, and trace identifiers for the current execution flow,
/// with a settable scope for background jobs and message handlers.
/// </summary>
public interface ICorrelationContext
{
    /// <summary>
    /// Gets the correlation identifier linking related operations across services.
    /// </summary>
    string CorrelationId { get; }

    /// <summary>
    /// Gets the causation identifier of the upstream command or event, if any.
    /// </summary>
    string? CausationId { get; }

    /// <summary>
    /// Gets the distributed trace identifier, if any.
    /// </summary>
    string? TraceId { get; }

    /// <summary>
    /// Begins a scoped correlation context for background jobs or handlers, restoring the previous values on dispose.
    /// </summary>
    IDisposable BeginScope(string correlationId, string? causationId = null, string? traceId = null);
}
