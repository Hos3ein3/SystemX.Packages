using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Auditing;

/// <summary>
/// Persists audit trail entries. Implemented by the persistence or infrastructure layer.
/// Entities marked with <c>IAuditIgnore</c> are skipped; properties of <c>IPersonalData</c> entities are masked by default.
/// </summary>
public interface IAuditWriter
{
    /// <summary>
    /// Writes a batch of audit entries.
    /// </summary>
    ValueTask WriteAsync(IReadOnlyList<IAuditEntry> entries, CancellationToken cancellationToken = default);
}
