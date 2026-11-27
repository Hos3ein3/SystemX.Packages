using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Read-only store for looking up tenant metadata.
/// </summary>
public interface ITenantStore
{
    /// <summary>
    /// Finds a tenant by its <see cref="TenantId"/>.
    /// </summary>
    ValueTask<TenantInfo?> FindByIdAsync(TenantId tenantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Finds a tenant by its public identifier (for example subdomain or slug).
    /// </summary>
    ValueTask<TenantInfo?> FindByIdentifierAsync(string identifier, CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns all active tenants.
    /// </summary>
    ValueTask<IReadOnlyList<TenantInfo>> GetAllActiveAsync(CancellationToken cancellationToken = default);
}
