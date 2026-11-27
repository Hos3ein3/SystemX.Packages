using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Tenancy;

namespace SystemX.Application.Context;

/// <summary>
/// Aggregates ambient application execution context (<see cref="ICurrentUser"/>,
/// <see cref="ITenantProvider"/>, and <see cref="ICorrelationContext"/>).
/// </summary>
public sealed class AppContext
{
    /// <summary>
    /// Initializes a new instance of <see cref="AppContext"/>.
    /// </summary>
    public AppContext(
        ICurrentUser currentUser,
        ITenantProvider tenantProvider,
        ICorrelationContext correlationContext)
    {
        CurrentUser = Guard.Against.Null(currentUser);
        TenantProvider = Guard.Against.Null(tenantProvider);
        CorrelationContext = Guard.Against.Null(correlationContext);
    }

    /// <summary>Gets the current user context.</summary>
    public ICurrentUser CurrentUser { get; }

    /// <summary>Gets the current tenant provider.</summary>
    public ITenantProvider TenantProvider { get; }

    /// <summary>Gets the current correlation context.</summary>
    public ICorrelationContext CorrelationContext { get; }
}
