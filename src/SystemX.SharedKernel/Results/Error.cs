using System.Collections.Generic;

namespace SystemX.SharedKernel.Results;

/// <summary>
/// Represents an expected, structured error with a machine-readable code, human-readable message, and category.
/// </summary>
/// <param name="Code">The machine-readable error code (convention: <c>Area.Reason</c>).</param>
/// <param name="Message">The human-readable error description.</param>
/// <param name="Type">The category of the error.</param>
/// <param name="Metadata">Optional read-only metadata associated with the error.</param>
public sealed record Error(
    string Code,
    string Message,
    ErrorType Type = ErrorType.Failure,
    IReadOnlyDictionary<string, object?>? Metadata = null)
{
    /// <summary>
    /// Represents the absence of an error.
    /// </summary>
    public static readonly Error None = new(string.Empty, string.Empty, ErrorType.Failure);

    /// <summary>
    /// Creates a general failure <see cref="Error"/>.
    /// </summary>
    public static Error Failure(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
        => new(code, message, ErrorType.Failure, metadata);

    /// <summary>
    /// Creates a validation <see cref="Error"/>.
    /// </summary>
    public static Error Validation(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
        => new(code, message, ErrorType.Validation, metadata);

    /// <summary>
    /// Creates a not-found <see cref="Error"/>.
    /// </summary>
    public static Error NotFound(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
        => new(code, message, ErrorType.NotFound, metadata);

    /// <summary>
    /// Creates a conflict <see cref="Error"/>.
    /// </summary>
    public static Error Conflict(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
        => new(code, message, ErrorType.Conflict, metadata);

    /// <summary>
    /// Creates an unauthorized <see cref="Error"/>.
    /// </summary>
    public static Error Unauthorized(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
        => new(code, message, ErrorType.Unauthorized, metadata);

    /// <summary>
    /// Creates a forbidden <see cref="Error"/>.
    /// </summary>
    public static Error Forbidden(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
        => new(code, message, ErrorType.Forbidden, metadata);

    /// <summary>
    /// Creates an unexpected <see cref="Error"/>.
    /// </summary>
    public static Error Unexpected(
        string code,
        string message,
        IReadOnlyDictionary<string, object?>? metadata = null)
        => new(code, message, ErrorType.Unexpected, metadata);
}
