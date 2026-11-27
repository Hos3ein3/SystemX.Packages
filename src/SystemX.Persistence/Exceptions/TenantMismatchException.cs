using System;
using SystemX.Persistence.Errors;

namespace SystemX.Persistence.Exceptions;

/// <summary>
/// Exception thrown when an entity's <c>TenantId</c> does not match the active tenant context
/// or when an attempt is made to mutate <c>TenantId</c> on an existing entity.
/// </summary>
public sealed class TenantMismatchException : Exception
{
    /// <summary>Gets the machine-readable error code.</summary>
    public string Code => PersistenceErrors.TenantMismatch;

    /// <summary>
    /// Initializes a new instance of <see cref="TenantMismatchException"/>.
    /// </summary>
    public TenantMismatchException(string message)
        : base(message)
    {
    }
}
