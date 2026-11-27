namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Non-generic shortcut for <see cref="IRowTenant{TTenantId}"/> using <see cref="string"/> as the tenant identifier type.
/// </summary>
public interface IRowTenant : IRowTenant<string>;
