using SystemX.SharedKernel.Pipeline;
using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.SharedKernel.Tests.Pipeline;

public sealed class PipelineResultHelperTests
{
    [Fact]
    public void TryCreateFailure_ForResultAndGenericResult_ReturnsFailedInstance()
    {
        Error err = Error.Validation(ErrorCodes.Common.Validation, "Invalid");

        Assert.True(PipelineResultHelper.TryCreateFailure([err], out Result r1));
        Assert.True(r1.IsFailure);
        Assert.Single(r1.GetErrors());

        Assert.True(PipelineResultHelper.TryCreateFailure([err], out Result<string> r2));
        Assert.True(r2.IsFailure);
        Assert.Equal(ErrorType.Validation, r2.GetErrors()[0].Type);

        Assert.False(PipelineResultHelper.TryCreateFailure([err], out string? r3));
        Assert.Null(r3);
    }

    [Fact]
    public void PipelineOrder_IsOrderedFromLoggingToTransaction()
    {
        Assert.True(PipelineOrder.Logging < PipelineOrder.Validation);
        Assert.True(PipelineOrder.Validation < PipelineOrder.Idempotency);
        Assert.True(PipelineOrder.Idempotency < PipelineOrder.Transaction);
    }
}
