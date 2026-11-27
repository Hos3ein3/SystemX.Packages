using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.ValueObjects;

/// <summary>
/// Immutable percentage value constrained to [0, 100].
/// </summary>
[Experimental("SX0001")]
public sealed class Percentage : ValueObject
{
    private Percentage(decimal value)
    {
        Value = value;
    }

    /// <summary>Gets the percentage value in [0, 100].</summary>
    public decimal Value { get; }

    /// <summary>Gets the fractional representation (<see cref="Value"/> / 100).</summary>
    public decimal Fraction => Value / 100m;

    /// <summary>
    /// Creates a validated <see cref="Percentage"/> in [0, 100].
    /// </summary>
    public static Result<Percentage> Create(decimal value)
    {
        if (value < 0m || value > 100m)
        {
            return Error.Validation("ValueObjects.PercentageOutOfRange", "Percentage must be between 0 and 100.");
        }

        return new Percentage(value);
    }

    /// <summary>
    /// Creates a <see cref="Percentage"/> from trusted input, throwing <see cref="BaseDomainException"/> if invalid.
    /// </summary>
    public static Percentage From(decimal value)
    {
        Result<Percentage> result = Create(value);
        return result.TryGetValue(out Percentage? pct)
            ? pct
            : throw new BaseDomainException(result.GetErrors()[0].Message, result.GetErrors()[0].Code);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }

    /// <inheritdoc />
    public override string ToString()
        => string.Create(CultureInfo.InvariantCulture, $"{Value:0.##}%");
}
