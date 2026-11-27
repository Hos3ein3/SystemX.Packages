using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.Application.Handlers;
using SystemX.Application.Tests.Fakes;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;
using SystemX.SharedKernel.Tenancy;
using SystemX.SharedKernel.Time;
using Xunit;
using AppContext = SystemX.Application.Context.AppContext;

namespace SystemX.Application.Tests.Handlers;

public sealed class BaseQueryHandlerTests
{
    private sealed record Item(int Id, string Name);
    private sealed record ItemDto(int Id, string Name);
    private sealed record ListItemsQuery(ListRequest Request) : IQuery<PagedResult<ItemDto>>;

    private sealed class FakeItemRepository(List<Item> items) : IReadRepository<Item>
    {
        public ValueTask<Item?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default) where TId : notnull
            => ValueTask.FromResult<Item?>(null);

        public ValueTask<Item?> FirstOrDefaultAsync(ISpecification<Item> specification, CancellationToken cancellationToken = default)
            => ValueTask.FromResult<Item?>(null);

        public ValueTask<Item?> SingleOrDefaultAsync(ISpecification<Item> specification, CancellationToken cancellationToken = default)
            => ValueTask.FromResult<Item?>(null);

        public ValueTask<IReadOnlyList<Item>> ListAsync(ISpecification<Item> specification, CancellationToken cancellationToken = default)
            => ValueTask.FromResult<IReadOnlyList<Item>>(items);

        public ValueTask<IReadOnlyList<TResult>> ListAsync<TResult>(ISpecification<Item, TResult> specification, CancellationToken cancellationToken = default)
            => ValueTask.FromResult<IReadOnlyList<TResult>>([]);

        public ValueTask<long> CountAsync(ISpecification<Item> specification, CancellationToken cancellationToken = default)
            => ValueTask.FromResult<long>(items.Count);

        public ValueTask<bool> AnyAsync(ISpecification<Item> specification, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(items.Count > 0);

        public ValueTask<PagedResult<Item>> PagedAsync(ISpecification<Item> specification, CancellationToken cancellationToken = default)
        {
            IEnumerable<Item> query = items;
            foreach (var criterion in specification.Criteria)
            {
                query = query.Where(criterion.Compile());
            }

            List<Item> filtered = query.ToList();
            List<Item> page = filtered
                .Skip(specification.Skip ?? 0)
                .Take(specification.Take ?? 20)
                .ToList();

            return ValueTask.FromResult(new PagedResult<Item>
            {
                Items = page,
                PageNumber = 1,
                PageSize = specification.Take ?? 20,
                TotalCount = filtered.Count,
            });
        }
    }

    private sealed class ListItemsHandler(
        ILogger logger,
        IClock clock,
        AppContext ctx,
        IReadRepository<Item> repo)
        : BaseListQueryHandler<ListItemsQuery, Item, ItemDto>(logger, clock, ctx, repo)
    {
        protected override FieldMap<Item> FieldMap { get; } = new FieldMap<Item>()
            .Register("id", x => x.Id)
            .Register("name", x => x.Name);

        protected override ListRequest GetListRequest(ListItemsQuery query) => query.Request;

        protected override ItemDto MapToDto(Item entity) => new(entity.Id, entity.Name);
    }

    [Fact]
    public async Task BaseListQueryHandler_PagesAndRejectsUnknownFields()
    {
        FakeItemRepository repo = new([new Item(1, "A"), new Item(2, "B")]);
        AppContext ctx = new(AnonymousCurrentUser.Instance, NoTenantProvider.Instance, new FakeCorrelationContext());
        ListItemsHandler handler = new(new FakeLogger<ListItemsHandler>(), new FixedClock(), ctx, repo);

        Result<PagedResult<ItemDto>> ok = await handler.HandleAsync(new ListItemsQuery(new ListRequest()));
        Assert.Equal(2, ok.ValueOrThrow().Items.Count);

        Result<PagedResult<ItemDto>> bad = await handler.HandleAsync(new ListItemsQuery(new ListRequest
        {
            Sorts = [new SortDescriptor { Field = "invalid", Direction = SortDirection.Ascending }],
        }));
        Assert.True(bad.IsFailure);
        Assert.Equal(ErrorType.Validation, bad.GetErrors()[0].Type);
    }
}
