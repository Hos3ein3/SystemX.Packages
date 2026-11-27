using System;
using System.Collections.Generic;
using System.Linq;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Specifications;
using Xunit;

namespace SystemX.SharedKernel.Tests.Specifications;

public sealed class SpecificationTests
{
    private sealed record Item(int Id, string Name, int Price, bool IsActive);

    private sealed class ActiveSpec : Specification<Item>
    {
        public ActiveSpec()
        {
            Where(x => x.IsActive);
            OrderBy(x => x.Name);
            Paginate(0, 10);
        }
    }

    private sealed class ExpensiveSpec : Specification<Item>
    {
        public ExpensiveSpec(int minPrice)
        {
            Where(x => x.Price >= minPrice);
        }
    }

    [Fact]
    public void And_Or_Not_RebindParametersAndEvaluateCorrectly()
    {
        List<Item> items =
        [
            new(1, "Alpha", 10, true),
            new(2, "Beta", 100, true),
            new(3, "Gamma", 200, false),
            new(4, "Delta", 50, false),
        ];

        ActiveSpec active = new();
        ExpensiveSpec expensive = new(100);

        Specification<Item> activeAndExpensive = active.And(expensive);
        Func<Item, bool> andFn = activeAndExpensive.Criteria[0].Compile();
        Assert.Equal([2], items.Where(andFn).Select(x => x.Id));

        Specification<Item> activeOrExpensive = active.Or(expensive);
        Func<Item, bool> orFn = activeOrExpensive.Criteria[0].Compile();
        Assert.Equal([1, 2, 3], items.Where(orFn).Select(x => x.Id));

        Specification<Item> notActive = active.Not();
        Func<Item, bool> notFn = notActive.Criteria[0].Compile();
        Assert.Equal([3, 4], items.Where(notFn).Select(x => x.Id));
    }

    [Fact]
    public void ForCount_RemovesSortingAndPaging()
    {
        ActiveSpec active = new();
        Assert.True(active.IsPagingEnabled);
        Assert.NotEmpty(active.Sorts);

        Specification<Item> countSpec = active.ForCount();
        Assert.False(countSpec.IsPagingEnabled);
        Assert.Null(countSpec.Skip);
        Assert.Null(countSpec.Take);
        Assert.Empty(countSpec.Sorts);
        Assert.Single(countSpec.Criteria);
    }
}
