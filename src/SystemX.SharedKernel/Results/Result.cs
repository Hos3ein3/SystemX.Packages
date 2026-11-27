using System.Collections.Generic;

namespace SystemX.SharedKernel.Results;

/// <summary>
/// Represents the outcome of an operation that either succeeds (<see cref="Ok"/>) or fails (<see cref="Failure"/>).
/// </summary>
public union Result(Ok, Failure)
{
    /// <summary>
    /// Gets a value indicating whether the result represents success.
    /// </summary>
    public bool IsSuccess => Value is Ok;

    /// <summary>
    /// Gets a value indicating whether the result represents failure.
    /// </summary>
    public bool IsFailure => Value is Failure;

    /// <summary>
    /// Creates a successful <see cref="Result"/>.
    /// </summary>
    public static Result Success() => Ok.Value;

    /// <summary>
    /// Creates a failed <see cref="Result"/> from a single <see cref="Error"/>.
    /// </summary>
    public static Result Fail(Error error) => new Failure(error);

    /// <summary>
    /// Creates a failed <see cref="Result"/> from multiple <see cref="Error"/> instances.
    /// </summary>
    public static Result Fail(IEnumerable<Error> errors) => new Failure(errors);

    /// <summary>
    /// Implicitly converts an <see cref="Error"/> to a failed <see cref="Result"/>.
    /// </summary>
    public static implicit operator Result(Error error) => new Failure(error);
}
