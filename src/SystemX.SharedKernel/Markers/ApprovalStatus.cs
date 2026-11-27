namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Represents the approval workflow state of an <see cref="IApprovable"/> entity.
/// </summary>
public enum ApprovalStatus
{
    /// <summary>
    /// Awaiting review or approval.
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Approved.
    /// </summary>
    Approved = 1,

    /// <summary>
    /// Rejected.
    /// </summary>
    Rejected = 2,
}
