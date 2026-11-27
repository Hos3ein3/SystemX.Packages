using SystemX.SharedKernel.Domain;
using Xunit;

namespace SystemX.SharedKernel.Tests.Domain;

public sealed class EnumerationTests
{
    private sealed class CardType : Enumeration<CardType>
    {
        public static readonly CardType Visa = new(1, "Visa", "Visa Card", "Standard Visa");
        public static readonly CardType Mastercard = new(2, "Mastercard");

        private CardType(int id, string name, string? display = null, string? description = null)
            : base(id, name, display, description)
        {
        }
    }

    [Fact]
    public void GetAll_FromId_FromName_AndComparisons_Work()
    {
        Assert.Equal(2, CardType.GetAll().Count);
        Assert.Same(CardType.Visa, CardType.FromId(1));
        Assert.Same(CardType.Mastercard, CardType.FromName("mastercard", ignoreCase: true));

        Assert.True(CardType.TryFromId(2, out CardType? mc));
        Assert.Same(CardType.Mastercard, mc);

        Assert.False(CardType.TryFromId(99, out _));
        Assert.False(CardType.TryFromName("amex", ignoreCase: true, out _));

        Assert.Throws<BaseDomainException>(() => CardType.FromId(99));
        Assert.Throws<BaseDomainException>(() => CardType.FromName("visa", ignoreCase: false));

        Assert.True(CardType.Visa < CardType.Mastercard);
        Assert.True(CardType.Mastercard > CardType.Visa);
        Assert.Equal("Visa", CardType.Visa.ToString());
        Assert.Equal("Visa Card", CardType.Visa.Display);
        Assert.Equal("Standard Visa", CardType.Visa.Description);
    }
}
