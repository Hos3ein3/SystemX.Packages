using System;
using System.Collections.Generic;
using System.Linq;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;
using Xunit;

namespace SystemX.SharedKernel.Tests.Specifications;

public sealed class ListSpecificationTests
{
    private sealed record Product(int Id, string Name, decimal Price, string? Tag);

    private static FieldMap<Product> CreateMap() => new FieldMap<Product>()
        .Register("id", x => x.Id)
        .Register("name", x => x.Name)
        .Register("price", x => x.Price)
        .Register("tag", x => x.Tag!, sortable: false, filterable: true)
        .Register("secret", x => x.Name, sortable: false, filterable: false);

    private static readonly List<Product> Products =
    [
        new(1, "Apple", 10m, "fruit"),
        new(2, "Apricot", 20m, "fruit"),
        new(3, "Banana", 30m, null),
        new(4, "Carrot", 40m, "veg"),
    ];

    [Theory]
    [InlineData(FilterOperator.Equals, "name", "Apple", null, new[] { 1 })]
    [InlineData(FilterOperator.NotEquals, "name", "Apple", null, new[] { 2, 3, 4 })]
    [InlineData(FilterOperator.Contains, "name", "ri", null, new[] { 2 })]
    [InlineData(FilterOperator.StartsWith, "name", "Ap", null, new[] { 1, 2 })]
    [InlineData(FilterOperator.EndsWith, "name", "ot", null, new[] { 2, 4 })]
    [InlineData(FilterOperator.GreaterThan, "price", "20", null, new[] { 3, 4 })]
    [InlineData(FilterOperator.GreaterThanOrEqual, "price", "20", null, new[] { 2, 3, 4 })]
    [InlineData(FilterOperator.LessThan, "price", "30", null, new[] { 1, 2 })]
    [InlineData(FilterOperator.LessThanOrEqual, "price", "30", null, new[] { 1, 2, 3 })]
    [InlineData(FilterOperator.Between, "price", "20", "30", new[] { 2, 3 })]
    [InlineData(FilterOperator.IsNull, "tag", null, null, new[] { 3 })]
    [InlineData(FilterOperator.IsNotNull, "tag", null, null, new[] { 1, 2, 4 })]
    public void From_EvaluatesAllFilterOperatorsInMemory(
        FilterOperator op,
        string field,
        object? value,
        object? secondValue,
        int[] expectedIds)
    {
        ListRequest request = new()
        {
            Filters = new FilterGroup
            {
                Filters = [new FilterDescriptor { Field = field, Operator = op, Value = value, SecondValue = secondValue }],
            },
        };

        Result<ListSpecification<Product>> result = ListSpecification<Product>.From(request, CreateMap());
        Assert.True(result.IsSuccess);

        ListSpecification<Product> spec = result.ValueOrThrow();
        Func<Product, bool> predicate = spec.Criteria[0].Compile();
        int[] actualIds = Products.Where(predicate).Select(p => p.Id).ToArray();

        Assert.Equal(expectedIds, actualIds);
    }

    [Fact]
    public void From_InOperator_EvaluatesCorrectly()
    {
        ListRequest request = new()
        {
            Filters = new FilterGroup
            {
                Filters = [new FilterDescriptor { Field = "id", Operator = FilterOperator.In, Value = new[] { "1", "4" } }],
            },
        };

        ListSpecification<Product> spec = ListSpecification<Product>.From(request, CreateMap()).ValueOrThrow();
        Func<Product, bool> predicate = spec.Criteria[0].Compile();

        Assert.Equal([1, 4], Products.Where(predicate).Select(p => p.Id));
    }

    [Fact]
    public void From_AddsIdTieBreakerWhenMissing()
    {
        ListRequest request = new()
        {
            Sorts = [new SortDescriptor { Field = "price", Direction = SortDirection.Descending }],
        };

        ListSpecification<Product> spec = ListSpecification<Product>.From(request, CreateMap()).ValueOrThrow();

        Assert.Equal(2, spec.Sorts.Count);
        Assert.Equal(SortDirection.Descending, spec.Sorts[0].Direction);
        Assert.Equal(SortDirection.Ascending, spec.Sorts[1].Direction);
    }

    [Fact]
    public void From_UnknownOrDisallowedField_ReturnsValidationError()
    {
        ListRequest request = new()
        {
            Sorts = [new SortDescriptor { Field = "tag", Direction = SortDirection.Ascending }],
            Filters = new FilterGroup
            {
                Filters = [new FilterDescriptor { Field = "unknown", Operator = FilterOperator.Equals, Value = "x" }],
            },
        };

        Result<ListSpecification<Product>> result = ListSpecification<Product>.From(request, CreateMap());

        Assert.True(result.IsFailure);
        Assert.Equal(2, result.GetErrors().Count);
        Assert.All(result.GetErrors(), e => Assert.Equal(ErrorType.Validation, e.Type));
    }
}
