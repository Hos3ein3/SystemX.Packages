#pragma warning disable SX0001
using System;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.ValueObjects;
using Xunit;

namespace SystemX.SharedKernel.Tests.ValueObjects;

public sealed class ValueObjectsTests
{
    [Fact]
    public void Currency_ValidatesIso4217()
    {
        Currency usd = Currency.From("usd");
        Assert.Equal("USD", usd.Code);
        Assert.Equal(Currency.Usd, usd);

        Assert.True(Currency.Create("US").IsFailure);
        Assert.True(Currency.Create("12A").IsFailure);
        Assert.Throws<BaseDomainException>(() => Currency.From(""));
    }

    [Fact]
    public void Money_EnforcesSameCurrency_AndFormatsInvariant()
    {
        Money a = Money.From(10.5m, Currency.Eur);
        Money b = Money.From(4.5m, Currency.Eur);
        Money usd = Money.From(5m, Currency.Usd);

        Assert.Equal(15.0m, (a + b).Amount);
        Assert.Equal(6.0m, (a - b).Amount);
        Assert.Equal("10.50 EUR", a.ToString());

        Assert.True(a.Add(usd).IsFailure);
        Assert.Throws<BaseDomainException>(() => a + usd);
        Assert.Throws<BaseDomainException>(() => a - usd);
    }

    [Fact]
    public void Email_NormalizesAndValidates()
    {
        Email email = Email.From("  Alice@Example.COM ");
        Assert.Equal("alice@example.com", email.Value);

        Assert.True(Email.Create("not-an-email").IsFailure);
        Assert.Throws<BaseDomainException>(() => Email.From("bad"));
    }

    [Fact]
    public void PhoneNumber_NormalizesAndValidates()
    {
        PhoneNumber phone = PhoneNumber.From("+49 30 1234-5678");
        Assert.Equal("+493012345678", phone.Value);

        Assert.True(PhoneNumber.Create("123").IsFailure);
    }

    [Fact]
    public void DateRange_ValidatesOrder_AndChecksContainsAndOverlaps()
    {
        DateTimeOffset t1 = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset t2 = new(2026, 1, 10, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset t3 = new(2026, 1, 5, 0, 0, 0, TimeSpan.Zero);
        DateTimeOffset t4 = new(2026, 1, 15, 0, 0, 0, TimeSpan.Zero);

        DateRange r1 = DateRange.From(t1, t2);
        DateRange r2 = DateRange.From(t3, t4);

        Assert.True(r1.Contains(t3));
        Assert.True(r1.Overlaps(r2));
        Assert.True(DateRange.Create(t2, t1).IsFailure);
    }

    [Fact]
    public void Percentage_ValidatesBounds_AndFormats()
    {
        Percentage p = Percentage.From(12.5m);
        Assert.Equal(0.125m, p.Fraction);
        Assert.Equal("12.5%", p.ToString());

        Assert.True(Percentage.Create(-0.1m).IsFailure);
        Assert.True(Percentage.Create(100.1m).IsFailure);
    }

    [Fact]
    public void Address_ValidatesRequiredFields_AndEquality()
    {
        Address a1 = Address.From("1 Main St", "Berlin", "10115", "DE");
        Address a2 = Address.From("1 Main St", "Berlin", "10115", "DE");

        Assert.Equal(a1, a2);
        Assert.Equal("1 Main St, 10115 Berlin, DE", a1.ToString());

        Result<Address> invalid = Address.Create("", "", "", "");
        Assert.True(invalid.IsFailure);
        Assert.Equal(4, invalid.GetErrors().Count);
    }
}
