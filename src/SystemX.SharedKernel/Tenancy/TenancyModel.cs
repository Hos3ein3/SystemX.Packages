namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Describes the data isolation strategy used for a tenant.
/// </summary>
public enum TenancyModel
{
    /// <summary>
    /// Single tenant or host-only shared data.
    /// </summary>
    None = 0,

    /// <summary>
    /// Shared database and schema with a tenant identifier column.
    /// </summary>
    Row = 1,

    /// <summary>
    /// Shared database with an isolated schema per tenant.
    /// </summary>
    Schema = 2,

    /// <summary>
    /// Dedicated database per tenant.
    /// </summary>
    Database = 3,
}
