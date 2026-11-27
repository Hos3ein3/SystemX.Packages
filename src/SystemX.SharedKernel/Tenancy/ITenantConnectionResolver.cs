using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Resolves connection strings for dedicated-database tenants, keeping secrets out of <see cref="TenantInfo"/> in production.
/// </summary>
public interface ITenantConnectionResolver
{
    /// <summary>
    /// Resolves the connection string for <paramref name="tenantId"/>, or <see langword="null"/> if not applicable.
    /// </summary>
    ValueTask<string?> ResolveConnectionStringAsync(TenantId tenantId, CancellationToken cancellationToken = default);
}
