using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Sagas;

/// <summary>
/// Persistence contract for loading and saving <see cref="ISagaState"/> instances.
/// </summary>
[Experimental("SX0002")]
public interface ISagaStore
{
    /// <summary>Finds a saga state by its identifier.</summary>
    ValueTask<ISagaState?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Finds a saga state by its correlation identifier.</summary>
    ValueTask<ISagaState?> FindByCorrelationIdAsync(string correlationId, CancellationToken cancellationToken = default);

    /// <summary>Persists a new or updated saga state.</summary>
    ValueTask SaveAsync(ISagaState state, CancellationToken cancellationToken = default);
}
