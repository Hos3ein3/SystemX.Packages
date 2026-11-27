using SystemX.SharedKernel.Querying;
using Xunit;

namespace SystemX.SharedKernel.Tests.Querying;

public sealed class ListRequestTests
{
    [Fact]
    public void PageRequest_ClampsPageNumberAndPageSize()
    {
        PageRequest tooLow = new(0, -5);
        Assert.Equal(1, tooLow.PageNumber);
        Assert.Equal(1, tooLow.PageSize);
        Assert.Equal(0, tooLow.Skip);

        PageRequest tooHigh = new(3, 500);
        Assert.Equal(3, tooHigh.PageNumber);
        Assert.Equal(PageRequest.MaxPageSize, tooHigh.PageSize);
        Assert.Equal(200, tooHigh.Skip);
    }

    [Fact]
    public void ListRequest_DefaultsAreValid()
    {
        ListRequest request = new();
        Assert.Equal(1, request.Page.PageNumber);
        Assert.Equal(PageRequest.DefaultPageSize, request.Page.PageSize);
        Assert.Empty(request.Sorts);
        Assert.Null(request.Filters);
        Assert.Null(request.Search);
    }
}
