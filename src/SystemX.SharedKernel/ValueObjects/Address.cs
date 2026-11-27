using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.ValueObjects;

/// <summary>
/// Immutable postal address value object.
/// </summary>
[Experimental("SX0001")]
public sealed class Address : ValueObject
{
    private Address(
        string street,
        string city,
        string postalCode,
        string country,
        string? state)
    {
        Street = street;
        City = city;
        PostalCode = postalCode;
        Country = country;
        State = state;
    }

    /// <summary>Gets the street line.</summary>
    public string Street { get; }

    /// <summary>Gets the city.</summary>
    public string City { get; }

    /// <summary>Gets the postal or ZIP code.</summary>
    public string PostalCode { get; }

    /// <summary>Gets the country name or ISO code.</summary>
    public string Country { get; }

    /// <summary>Gets the optional state, province, or region.</summary>
    public string? State { get; }

    /// <summary>
    /// Creates a validated <see cref="Address"/>.
    /// </summary>
    public static Result<Address> Create(
        string? street,
        string? city,
        string? postalCode,
        string? country,
        string? state = null)
    {
        List<Error> errors = [];
        if (string.IsNullOrWhiteSpace(street))
        {
            errors.Add(Error.Validation("ValueObjects.AddressStreetRequired", "Street is required."));
        }

        if (string.IsNullOrWhiteSpace(city))
        {
            errors.Add(Error.Validation("ValueObjects.AddressCityRequired", "City is required."));
        }

        if (string.IsNullOrWhiteSpace(postalCode))
        {
            errors.Add(Error.Validation("ValueObjects.AddressPostalCodeRequired", "Postal code is required."));
        }

        if (string.IsNullOrWhiteSpace(country))
        {
            errors.Add(Error.Validation("ValueObjects.AddressCountryRequired", "Country is required."));
        }

        if (errors.Count > 0)
        {
            return Result<Address>.Fail(errors);
        }

        return new Address(
            street!.Trim(),
            city!.Trim(),
            postalCode!.Trim(),
            country!.Trim(),
            string.IsNullOrWhiteSpace(state) ? null : state.Trim());
    }

    /// <summary>
    /// Creates an <see cref="Address"/> from trusted input, throwing <see cref="BaseDomainException"/> if invalid.
    /// </summary>
    public static Address From(
        string street,
        string city,
        string postalCode,
        string country,
        string? state = null)
    {
        Result<Address> result = Create(street, city, postalCode, country, state);
        return result.TryGetValue(out Address? address)
            ? address
            : throw new BaseDomainException(result.GetErrors()[0].Message, result.GetErrors()[0].Code);
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Street;
        yield return City;
        yield return State;
        yield return PostalCode;
        yield return Country;
    }

    /// <inheritdoc />
    public override string ToString()
        => State is null
            ? $"{Street}, {PostalCode} {City}, {Country}"
            : $"{Street}, {City}, {State} {PostalCode}, {Country}";
}
