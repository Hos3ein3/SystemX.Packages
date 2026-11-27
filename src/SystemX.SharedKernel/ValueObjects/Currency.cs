using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.ValueObjects;

/// <summary>
/// Represents an ISO 4217 currency code (3 uppercase ASCII letters).
/// </summary>
[Experimental("SX0001")]
public sealed class Currency : ValueObject
{
    /// <summary>US Dollar (USD).</summary>
    public static readonly Currency Usd = new("USD");

    /// <summary>Euro (EUR).</summary>
    public static readonly Currency Eur = new("EUR");

    /// <summary>British Pound Sterling (GBP).</summary>
    public static readonly Currency Gbp = new("GBP");

    private Currency(string code)
    {
        Code = code;
    }

    /// <summary>
    /// Gets the 3-letter ISO 4217 currency code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Creates a validated <see cref="Currency"/> from a 3-letter ISO 4217 code.
    /// </summary>
    public static Result<Currency> Create(string? code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Error.Validation("ValueObjects.CurrencyEmpty", "Currency code cannot be empty.");
        }

        string normalized = code.Trim().ToUpperInvariant();
        if (normalized.Length != 3 ||
            !char.IsAsciiLetterUpper(normalized[0]) ||
            !char.IsAsciiLetterUpper(normalized[1]) ||
            !char.IsAsciiLetterUpper(normalized[2]))
        {
            return Error.Validation("ValueObjects.CurrencyInvalid", $"'{code}' is not a valid 3-letter ISO 4217 currency code.");
        }

        return new Currency(normalized);
    }

    /// <summary>
    /// Creates a <see cref="Currency"/> from trusted input, throwing <see cref="BaseDomainException"/> if invalid.
    /// </summary>
    public static Currency From(string code)
    {
        Result<Currency> result = Create(code);
        return result.TryGetValue(out Currency? value)
            ? value
            : throw new BaseDomainException(result.GetErrors()[0].Message, result.GetErrors()[0].Code);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }

    /// <inheritdoc />
    public override string ToString() => Code;
}
