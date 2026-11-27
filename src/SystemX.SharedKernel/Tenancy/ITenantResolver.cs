using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Resolves the current <see cref="TenantInfo"/> for an incoming request or operation.
/// </summary>
public interface ITenantResolver
{
    /// <summary>
    /// Resolves the current tenant, or returns <see langword="null"/> for host context.
    /// </summary>
    ValueTask<TenantInfo?> ResolveAsync(CancellationToken cancellationToken = default);
}
