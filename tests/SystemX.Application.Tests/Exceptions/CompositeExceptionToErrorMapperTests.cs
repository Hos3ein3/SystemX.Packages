using System;
using SystemX.Application.Exceptions;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.Application.Tests.Exceptions;

public sealed class CompositeExceptionToErrorMapperTests
{
    private sealed class TimeoutMapper : IExceptionToErrorMapper
    {
        public bool TryMap(Exception exception, out Error error)
        {
            if (exception is TimeoutException)
            {
                error = Error.Unexpected("Infra.Timeout", "Timed out");
                return true;
            }

            error = null!;
            return false;
        }
    }

    [Fact]
    public void TryMap_RunsRegisteredMappersInOrder()
    {
        CompositeExceptionToErrorMapper composite = new([new DomainExceptionMapper(), new TimeoutMapper()]);

        Assert.True(composite.TryMap(new BaseDomainException("Domain err", "D.Err"), out Error? e1));
        Assert.Equal("D.Err", e1.Code);

        Assert.True(composite.TryMap(new TimeoutException(), out Error? e2));
        Assert.Equal("Infra.Timeout", e2.Code);

        Assert.False(composite.TryMap(new NotSupportedException(), out _));
    }
}
