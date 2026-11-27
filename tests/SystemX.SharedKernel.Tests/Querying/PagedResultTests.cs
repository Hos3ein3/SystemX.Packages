using SystemX.SharedKernel.Querying;
using Xunit;

namespace SystemX.SharedKernel.Tests.Querying;

public sealed class PagedResultTests
{
    [Fact]
    public void PagedResult_ComputesTotalPagesHasPreviousHasNext_AndMaps()
    {
        PagedResult<int> page = new()
        {
            Items = [1, 2, 3],
            PageNumber = 2,
            PageSize = 3,
            TotalCount = 10,
        };

        Assert.Equal(4, page.TotalPages);
        Assert.True(page.HasPrevious);
        Assert.True(page.HasNext);

        PagedResult<string> mapped = page.Map(x => $"#{x}");
        Assert.Equal(["#1", "#2", "#3"], mapped.Items);
        Assert.Equal(10, mapped.TotalCount);
        Assert.Equal(4, mapped.TotalPages);
    }

    [Fact]
    public void Empty_ReturnsEmptyPage()
    {
        PagedResult<int> empty = PagedResult<int>.Empty(1, 20, 0);
        Assert.Empty(empty.Items);
        Assert.False(empty.HasPrevious);
        Assert.False(empty.HasNext);
        Assert.Equal(0, empty.TotalPages);
    }
}
