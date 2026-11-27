using System;
using SystemX.Application.Exceptions;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.Application.Tests.Exceptions;

public sealed class DomainExceptionMapperTests
{
    private sealed class SampleRule : IBusinessRule
    {
        public bool IsBroken() => true;
        public string Code => "Orders.Empty";
        public string Message => "Order must have items.";
    }

    [Fact]
    public void TryMap_MapsBusinessRuleAndDomainExceptions_AndIgnoresOthers()
    {
        DomainExceptionMapper mapper = new();

        Assert.True(mapper.TryMap(new BusinessRuleValidationException(new SampleRule()), out Error? ruleError));
        Assert.Equal(ErrorType.Validation, ruleError.Type);
        Assert.Equal("Orders.Empty", ruleError.Code);

        Assert.True(mapper.TryMap(new BaseDomainException("Bad state", "Orders.BadState"), out Error? domainError));
        Assert.Equal(ErrorType.Failure, domainError.Type);
        Assert.Equal("Orders.BadState", domainError.Code);

        Assert.False(mapper.TryMap(new InvalidOperationException("boom"), out _));
    }
}
