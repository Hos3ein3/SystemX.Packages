using SystemX.SharedKernel.Results;

namespace SystemX.Application.Errors;

/// <summary>
/// Well-known application-layer error codes following the <c>Area.Reason</c> convention.
/// </summary>
public static class ApplicationErrors
{
    /// <summary>Error code for a validation failure.</summary>
    public const string ValidationFailed = "Application.ValidationFailed";

    /// <summary>Error code for a forbidden action (missing permission).</summary>
    public const string Forbidden = "Application.Forbidden";

    /// <summary>Error code for an unauthenticated caller.</summary>
    public const string Unauthorized = "Application.Unauthorized";

    /// <summary>Error code for an optimistic concurrency conflict.</summary>
    public const string ConcurrencyConflict = "Application.ConcurrencyConflict";

    /// <summary>Error code for an idempotency conflict (different payload or in-progress request).</summary>
    public const string IdempotencyConflict = "Application.Idempotency.Conflict";

    /// <summary>Error code when domain event dispatch exceeds the configured maximum recursion depth.</summary>
    public const string DomainEventDepthExceeded = "Application.DomainEventDepthExceeded";

    /// <summary>Error code when a requested entity is not found.</summary>
    public const string NotFound = "Application.NotFound";

    /// <summary>Creates a forbidden <see cref="Error"/> for a missing permission.</summary>
    public static Error MissingPermission(string permission)
        => Error.Forbidden(Forbidden, $"Caller lacks required permission '{permission}'.");

    /// <summary>Creates an unauthorized <see cref="Error"/>.</summary>
    public static Error Unauthenticated()
        => Error.Unauthorized(Unauthorized, "Authentication is required.");

    /// <summary>Creates an idempotency conflict <see cref="Error"/>.</summary>
    public static Error IdempotencyConflictError(string message)
        => Error.Conflict(IdempotencyConflict, message);

    /// <summary>Creates a domain event depth exceeded <see cref="Error"/>.</summary>
    public static Error MaxDomainEventDepth(int maxDepth)
        => Error.Failure(DomainEventDepthExceeded, $"Domain event dispatch exceeded the maximum depth of {maxDepth}.");

    /// <summary>Creates a not-found <see cref="Error"/>.</summary>
    public static Error EntityNotFound(string entityName, object id)
        => Error.NotFound(NotFound, $"{entityName} '{id}' was not found.");
}
