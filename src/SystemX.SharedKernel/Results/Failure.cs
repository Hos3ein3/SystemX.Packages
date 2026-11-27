using System;
using System.Collections.Generic;
using System.Linq;

namespace SystemX.SharedKernel.Results;

/// <summary>
/// Represents a failed outcome containing one or more <see cref="Error"/> instances.
/// </summary>
public sealed record Failure
{
    /// <summary>
    /// Initializes a new <see cref="Failure"/> with a single error.
    /// </summary>
    /// <param name="error">The error describing the failure.</param>
    public Failure(Error error)
    {
        ArgumentNullException.ThrowIfNull(error);
        Errors = [error];
    }

    /// <summary>
    /// Initializes a new <see cref="Failure"/> with one or more errors.
    /// </summary>
    /// <param name="errors">The errors describing the failure.</param>
    public Failure(IEnumerable<Error> errors)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Error[] materialized = errors.ToArray();
        if (materialized.Length == 0)
        {
            throw new ArgumentException("A failure must contain at least one error.", nameof(errors));
        }

        Errors = materialized;
    }

    /// <summary>
    /// Gets the read-only list of errors associated with this failure.
    /// </summary>
    public IReadOnlyList<Error> Errors { get; }

    /// <summary>
    /// Gets the first error in <see cref="Errors"/>.
    /// </summary>
    public Error PrimaryError => Errors[0];

    /// <summary>
    /// Implicitly converts a single <see cref="Error"/> to a <see cref="Failure"/>.
    /// </summary>
    public static implicit operator Failure(Error error) => new(error);

    /// <summary>
    /// Implicitly converts an array of <see cref="Error"/> instances to a <see cref="Failure"/>.
    /// </summary>
    public static implicit operator Failure(Error[] errors) => new((IEnumerable<Error>)errors);

    /// <summary>
    /// Implicitly converts a list of <see cref="Error"/> instances to a <see cref="Failure"/>.
    /// </summary>
    public static implicit operator Failure(List<Error> errors) => new((IEnumerable<Error>)errors);
}
