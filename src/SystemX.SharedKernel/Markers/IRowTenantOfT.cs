namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Marks an entity as belonging to a specific tenant in a row-level multi-tenancy model.
/// </summary>
/// <typeparam name="TTenantId">The tenant identifier type.</typeparam>
public interface IRowTenant<TTenantId>
{
    /// <summary>
    /// Gets the tenant identifier owning this row.
    /// </summary>
    TTenantId TenantId { get; }
}
