using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.ValueObjects;

/// <summary>
/// Immutable, validated phone number value object (E.164-compatible or 7..15 digits with optional leading '+').
/// </summary>
[Experimental("SX0001")]
public sealed partial class PhoneNumber : ValueObject
{
    private PhoneNumber(string value)
    {
        Value = value;
    }

    /// <summary>
    /// Gets the normalized phone number.
    /// </summary>
    public string Value { get; }

    /// <summary>
    /// Creates a validated <see cref="PhoneNumber"/>.
    /// </summary>
    public static Result<PhoneNumber> Create(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Error.Validation("ValueObjects.PhoneEmpty", "Phone number cannot be empty.");
        }

        string normalized = Regex.Replace(value.Trim(), @"[\s\-\(\)]", string.Empty);
        if (!PhoneRegex().IsMatch(normalized))
        {
            return Error.Validation("ValueObjects.PhoneInvalid", $"'{value}' is not a valid phone number.");
        }

        return new PhoneNumber(normalized);
    }

    /// <summary>
    /// Creates a <see cref="PhoneNumber"/> from trusted input, throwing <see cref="BaseDomainException"/> if invalid.
    /// </summary>
    public static PhoneNumber From(string value)
    {
        Result<PhoneNumber> result = Create(value);
        return result.TryGetValue(out PhoneNumber? phone)
            ? phone
            : throw new BaseDomainException(result.GetErrors()[0].Message, result.GetErrors()[0].Code);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    /// <inheritdoc />
    public override string ToString() => Value;

    [GeneratedRegex(@"^\+?[1-9]\d{6,14}$", RegexOptions.Compiled)]
    private static partial Regex PhoneRegex();
}
