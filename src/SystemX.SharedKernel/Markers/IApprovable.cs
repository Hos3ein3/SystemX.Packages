using System;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity that participates in an approval workflow.
/// </summary>
public interface IApprovable
{
    /// <summary>
    /// Gets the current approval status.
    /// </summary>
    ApprovalStatus ApprovalStatus { get; }

    /// <summary>
    /// Gets the identifier of the principal that approved or rejected the entity, if any.
    /// </summary>
    string? ApprovedBy { get; }

    /// <summary>
    /// Gets the UTC timestamp when the entity was approved or rejected, if any.
    /// </summary>
    DateTimeOffset? ApprovedOnUtc { get; }

    /// <summary>
    /// Gets the reason provided when <see cref="ApprovalStatus"/> is <see cref="Markers.ApprovalStatus.Rejected"/>, if any.
    /// </summary>
    string? RejectionReason { get; }
}
