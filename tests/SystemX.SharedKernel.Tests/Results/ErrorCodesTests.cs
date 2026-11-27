using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.SharedKernel.Tests.Results;

public sealed class ErrorCodesTests
{
    [Fact]
    public void CommonErrorCodes_FollowAreaDotReasonConvention()
    {
        Assert.Equal("Common.NotFound", ErrorCodes.Common.NotFound);
        Assert.Equal("Common.Conflict", ErrorCodes.Common.Conflict);
        Assert.Equal("Common.Unauthorized", ErrorCodes.Common.Unauthorized);
        Assert.Equal("Common.Forbidden", ErrorCodes.Common.Forbidden);
        Assert.Equal("Common.Validation", ErrorCodes.Common.Validation);
        Assert.Equal("Common.Unexpected", ErrorCodes.Common.Unexpected);
        Assert.Equal("Common.Failure", ErrorCodes.Common.Failure);
    }
}
