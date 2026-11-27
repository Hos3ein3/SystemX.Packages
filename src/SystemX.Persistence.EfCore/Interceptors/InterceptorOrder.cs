namespace SystemX.Persistence.EfCore.Interceptors;

/// <summary>
/// Execution order constants for SystemX EF Core interceptors.
/// Tenant runs first, then ID generation, concurrency tokens, soft-delete conversion
/// (so Deleted -&gt; Modified happens before audit), audit stamping, and finally diagnostics.
/// </summary>
public static class InterceptorOrder
{
    /// <summary>Tenant stamping and cross-tenant write protection.</summary>
    public const int Tenant = 100;

    /// <summary>Client-side primary key generation.</summary>
    public const int IdGeneration = 200;

    /// <summary>Optimistic concurrency token regeneration.</summary>
    public const int ConcurrencyToken = 300;

    /// <summary>Soft-delete state conversion (Deleted -&gt; Modified).</summary>
    public const int SoftDelete = 400;

    /// <summary>Creation and modification audit stamping.</summary>
    public const int Audit = 500;

    /// <summary>Slow-command diagnostics interceptor.</summary>
    public const int Diagnostics = 600;
}
