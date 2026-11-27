namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Exposes correlation and causation identifiers on an entity or record.
/// </summary>
public interface IHasCorrelation
{
    /// <summary>
    /// Gets the correlation identifier linking related operations.
    /// </summary>
    string? CorrelationId { get; }

    /// <summary>
    /// Gets the causation identifier of the upstream operation.
    /// </summary>
    string? CausationId { get; }
}
