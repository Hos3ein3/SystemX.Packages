using System.Collections.Generic;

namespace SystemX.SharedKernel.Results;

/// <summary>
/// Represents the outcome of an operation returning <typeparamref name="T"/> on success (<see cref="Ok{T}"/>)
/// or one or more errors on failure (<see cref="Failure"/>).
/// </summary>
/// <typeparam name="T">The type of the success value.</typeparam>
public union Result<T>(Ok<T>, Failure)
{
    /// <summary>
    /// Gets a value indicating whether the result represents success.
    /// </summary>
    public bool IsSuccess => Value is Ok<T>;

    /// <summary>
    /// Gets a value indicating whether the result represents failure.
    /// </summary>
    public bool IsFailure => Value is Failure;

    /// <summary>
    /// Creates a successful <see cref="Result{T}"/> carrying <paramref name="value"/>.
    /// </summary>
    public static Result<T> Success(T value) => new Ok<T>(value);

    /// <summary>
    /// Creates a failed <see cref="Result{T}"/> from a single <see cref="Error"/>.
    /// </summary>
    public static Result<T> Fail(Error error) => new Failure(error);

    /// <summary>
    /// Creates a failed <see cref="Result{T}"/> from multiple <see cref="Error"/> instances.
    /// </summary>
    public static Result<T> Fail(IEnumerable<Error> errors) => new Failure(errors);

    /// <summary>
    /// Implicitly converts a value of type <typeparamref name="T"/> to a successful <see cref="Result{T}"/>.
    /// </summary>
    public static implicit operator Result<T>(T value) => new Ok<T>(value);

    /// <summary>
    /// Implicitly converts an <see cref="Error"/> to a failed <see cref="Result{T}"/>.
    /// </summary>
    public static implicit operator Result<T>(Error error) => new Failure(error);
}
