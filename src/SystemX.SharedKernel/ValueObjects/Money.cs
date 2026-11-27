using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.ValueObjects;

/// <summary>
/// Immutable monetary amount paired with an ISO 4217 <see cref="Currency"/>.
/// Operations across different currencies never mix silently.
/// </summary>
[Experimental("SX0001")]
public sealed class Money : ValueObject
{
    private Money(decimal amount, Currency currency)
    {
        Amount = amount;
        Currency = currency;
    }

    /// <summary>
    /// Gets the monetary amount.
    /// </summary>
    public decimal Amount { get; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Currency Currency { get; }

    /// <summary>
    /// Creates a <see cref="Money"/> instance, returning a validation failure if <paramref name="currency"/> is null.
    /// </summary>
    public static Result<Money> Create(decimal amount, Currency? currency)
    {
        if (currency is null)
        {
            return Error.Validation("ValueObjects.MoneyCurrencyRequired", "Currency is required.");
        }

        return new Money(amount, currency);
    }

    /// <summary>
    /// Creates a <see cref="Money"/> instance from trusted input, throwing <see cref="BaseDomainException"/> if invalid.
    /// </summary>
    public static Money From(decimal amount, Currency currency)
    {
        ArgumentNullException.ThrowIfNull(currency);
        return new Money(amount, currency);
    }

    /// <summary>
    /// Returns a zero amount in the specified <paramref name="currency"/>.
    /// </summary>
    public static Money Zero(Currency currency) => From(0m, currency);

    /// <summary>
    /// Adds two <see cref="Money"/> values of the same currency, returning a failure if currencies differ.
    /// </summary>
    public Result<Money> Add(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (Currency != other.Currency)
        {
            return Error.Validation(
                "ValueObjects.CurrencyMismatch",
                $"Cannot add {other.Currency.Code} to {Currency.Code}.");
        }

        return new Money(Amount + other.Amount, Currency);
    }

    /// <summary>
    /// Subtracts <paramref name="other"/> from this value, returning a failure if currencies differ.
    /// </summary>
    public Result<Money> Subtract(Money other)
    {
        ArgumentNullException.ThrowIfNull(other);
        if (Currency != other.Currency)
        {
            return Error.Validation(
                "ValueObjects.CurrencyMismatch",
                $"Cannot subtract {other.Currency.Code} from {Currency.Code}.");
        }

        return new Money(Amount - other.Amount, Currency);
    }

    /// <summary>
    /// Adds two <see cref="Money"/> values, throwing <see cref="BaseDomainException"/> if currencies differ.
    /// </summary>
    public static Money operator +(Money left, Money right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        EnsureSameCurrency(left, right);
        return new Money(left.Amount + right.Amount, left.Currency);
    }

    /// <summary>
    /// Subtracts two <see cref="Money"/> values, throwing <see cref="BaseDomainException"/> if currencies differ.
    /// </summary>
    public static Money operator -(Money left, Money right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        EnsureSameCurrency(left, right);
        return new Money(left.Amount - right.Amount, left.Currency);
    }

    private static void EnsureSameCurrency(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new BaseDomainException(
                $"Currency mismatch: cannot combine {left.Currency.Code} and {right.Currency.Code}.",
                "ValueObjects.CurrencyMismatch");
        }
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Amount;
        yield return Currency;
    }

    /// <inheritdoc />
    public override string ToString()
        => string.Create(CultureInfo.InvariantCulture, $"{Amount:0.00} {Currency.Code}");
}
