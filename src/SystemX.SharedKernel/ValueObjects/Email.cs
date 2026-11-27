using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.ValueObjects;

/// <summary>
/// Immutable, validated email address value object (normalized to lowercase).
/// </summary>
[Experimental("SX0001")]
public sealed partial class Email : ValueObject
{
    private const int MaxLength = 254;

    private Email(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Gets the normalized email address.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Creates a validated <see cref="Email"/>.
    /// </summary>
    public static Result<Email> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Error.Validation("ValueObjects.EmailEmpty", "Email address cannot be empty.");
        }

        string normalized = value.Trim().ToLowerInvariant();
        if (normalized.Length > MaxLength || !EmailRegex().IsMatch(normalized))
        {
            return Error.Validation("ValueObjects.EmailInvalid", $"'{value}' is not a valid email address.");
        }

        return new Email(normalized);
    }

    /// <summary>
    /// Creates an <see cref="Email"/> from trusted input, throwing <see cref="BaseDomainException"/> if invalid.
    /// </summary>
    public static Email From(string value)
    {
        Result<Email> result = Create(value);
        return result.TryGetValue(out Email? email)
            ? email
            : throw new BaseDomainException(result.GetErrors()[0].Message, result.GetErrors()[0].Code);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled)]
    private static partial Regex EmailRegex();
}
