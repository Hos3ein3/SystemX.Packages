using System;

namespace SystemX.Persistence.EfCore.Tenancy;

/// <summary>
/// Allows system jobs and administrative operations to explicitly bypass tenant enforcement
/// in <c>TenantSaveChangesInterceptor</c>.
/// </summary>
public interface ITenantBypass
{
    /// <summary>Gets a value indicating whether tenant enforcement is currently bypassed.</summary>
    bool IsBypassed { get; }

    /// <summary>Begins a scoped tenant bypass, restoring the previous state on dispose.</summary>
    IDisposable BeginBypass();
}
