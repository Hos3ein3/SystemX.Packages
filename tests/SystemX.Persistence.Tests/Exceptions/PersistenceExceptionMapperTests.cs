using System;
using SystemX.Persistence.Errors;
using SystemX.Persistence.Exceptions;
using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.Persistence.Tests.Exceptions;

public sealed class PersistenceExceptionMapperTests
{
    private sealed class StubClassifier(PersistenceFailure failure) : IPersistenceExceptionClassifier
    {
        public PersistenceFailure Classify(Exception exception) => failure;
    }

    [Theory]
    [InlineData(PersistenceFailure.Concurrency, ErrorType.Conflict, PersistenceErrors.ConcurrencyConflict)]
    [InlineData(PersistenceFailure.UniqueConstraint, ErrorType.Conflict, PersistenceErrors.UniqueConstraintViolation)]
    [InlineData(PersistenceFailure.ForeignKey, ErrorType.Conflict, PersistenceErrors.ForeignKeyViolation)]
    [InlineData(PersistenceFailure.Deadlock, ErrorType.Unexpected, PersistenceErrors.Deadlock)]
    [InlineData(PersistenceFailure.Timeout, ErrorType.Unexpected, PersistenceErrors.Timeout)]
    [InlineData(PersistenceFailure.Transient, ErrorType.Unexpected, PersistenceErrors.TransientFailure)]
    public void TryMap_MapsClassifiedFailuresWithoutLeakingSql(
        PersistenceFailure failure,
        ErrorType expectedType,
        string expectedCode)
    {
        PersistenceExceptionMapper mapper = new(new StubClassifier(failure));
        Exception raw = new("SELECT * FROM SecretTable WHERE Password='123'; Server=prod;");

        Assert.True(mapper.TryMap(raw, out Error? error));
        Assert.Equal(expectedType, error.Type);
        Assert.Equal(expectedCode, error.Code);
        Assert.DoesNotContain("SecretTable", error.Message);
        Assert.DoesNotContain("Password", error.Message);
    }

    [Fact]
    public void TryMap_TenantMismatch_MapsToForbidden()
    {
        PersistenceExceptionMapper mapper = new(new DefaultPersistenceExceptionClassifier());
        Assert.True(mapper.TryMap(new TenantMismatchException("mismatch"), out Error? error));
        Assert.Equal(ErrorType.Forbidden, error.Type);
        Assert.Equal(PersistenceErrors.TenantMismatch, error.Code);
    }
}
