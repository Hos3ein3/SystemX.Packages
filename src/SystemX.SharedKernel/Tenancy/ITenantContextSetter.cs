using System;

namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Allows background jobs and tests to temporarily set the current tenant context.
/// </summary>
public interface ITenantContextSetter
{
    /// <summary>
    /// Begins a scoped tenant context, restoring the previous tenant when disposed.
    /// </summary>
    IDisposable BeginScope(TenantInfo? tenant);
}
