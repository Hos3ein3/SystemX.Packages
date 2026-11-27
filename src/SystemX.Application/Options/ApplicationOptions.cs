using System;

namespace SystemX.Application.Options;

/// <summary>
/// Configuration options for <c>SystemX.Application</c> dispatchers, validation, and pipeline decorators.
/// </summary>
public sealed class ApplicationOptions
{
    /// <summary>
    /// Gets or sets the maximum recursive domain event dispatch depth before failing. Defaults to 10.
    /// </summary>
    public int MaxDomainEventDepth { get; set; } = 10;

    /// <summary>
    /// Gets or sets a value indicating whether validation runs for all requests (<see langword="true"/>)
    /// or only requests marked with <c>IValidatedRequest</c> (<see langword="false"/>, default).
    /// </summary>
    public bool ValidateAllRequests { get; set; }

    /// <summary>Gets or sets whether the logging decorator is registered. Defaults to <see langword="true"/>.</summary>
    public bool EnableLoggingDecorator { get; set; } = true;

    /// <summary>Gets or sets whether the telemetry decorator is registered. Defaults to <see langword="true"/>.</summary>
    public bool EnableTelemetryDecorator { get; set; } = true;

    /// <summary>Gets or sets whether the authorization decorator is registered. Defaults to <see langword="true"/>.</summary>
    public bool EnableAuthorizationDecorator { get; set; } = true;

    /// <summary>Gets or sets whether the validation decorator is registered. Defaults to <see langword="true"/>.</summary>
    public bool EnableValidationDecorator { get; set; } = true;

    /// <summary>Gets or sets whether the idempotency decorator is registered for commands. Defaults to <see langword="true"/>.</summary>
    public bool EnableIdempotencyDecorator { get; set; } = true;

    /// <summary>Gets or sets whether the caching decorator is registered for queries. Defaults to <see langword="true"/>.</summary>
    public bool EnableCachingDecorator { get; set; } = true;

    /// <summary>
    /// Gets or sets the default expiration duration for idempotency records. Defaults to 24 hours.
    /// </summary>
    public TimeSpan IdempotencyExpiration { get; set; } = TimeSpan.FromHours(24);

    /// <summary>
    /// Gets the FluentValidation configuration options.
    /// </summary>
    public FluentValidationOptions FluentValidation { get; } = new();
}
