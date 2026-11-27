using SystemX.SharedKernel.Domain;
using Xunit;

namespace SystemX.SharedKernel.Tests.Domain;

public sealed class BusinessRuleTests
{
    private sealed class MustBePositiveRule(int value) : IBusinessRule
    {
        public bool IsBroken() => value <= 0;
        public string Code => "Order.QuantityMustBePositive";
        public string Message => "Quantity must be greater than zero.";
    }

    private sealed class TestEntity : BaseEntity
    {
        public void Validate(IBusinessRule rule) => CheckRule(rule);
    }

    [Fact]
    public void CheckRule_WhenBroken_ThrowsBusinessRuleValidationException()
    {
        TestEntity entity = new();
        MustBePositiveRule rule = new(0);

        BusinessRuleValidationException ex = Assert.Throws<BusinessRuleValidationException>(() => entity.Validate(rule));
        Assert.Same(rule, ex.BrokenRule);
        Assert.Equal(rule.Code, ex.Code);
        Assert.Equal(rule.Message, ex.Message);
    }

    [Fact]
    public void CheckRule_WhenSatisfied_DoesNotThrow()
    {
        TestEntity entity = new();
        entity.Validate(new MustBePositiveRule(5));
    }
}
