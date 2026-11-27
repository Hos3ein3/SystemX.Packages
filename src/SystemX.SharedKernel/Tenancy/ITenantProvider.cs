namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Read-only provider exposing the current tenant context.
/// </summary>
public interface ITenantProvider
{
    /// <summary>
    /// Gets the current tenant, or <see langword="null"/> when running in host context.
    /// </summary>
    TenantInfo? Current { get; }

    /// <summary>
    /// Gets a value indicating whether a tenant is active in the current context.
    /// </summary>
    bool HasTenant { get; }

    /// <summary>
    /// Gets a value indicating whether the current context is the host (no tenant).
    /// </summary>
    bool IsHost { get; }
}
