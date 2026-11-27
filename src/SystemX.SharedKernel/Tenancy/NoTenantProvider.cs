namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Default <see cref="ITenantProvider"/> representing a host / non-tenant context.
/// </summary>
public sealed class NoTenantProvider : ITenantProvider
{
    /// <summary>
    /// Shared singleton instance.
    /// </summary>
    public static readonly NoTenantProvider Instance = new();

    /// <inheritdoc />
    public TenantInfo? Current => null;

    /// <inheritdoc />
    public bool HasTenant => false;

    /// <inheritdoc />
    public bool IsHost => true;
}
