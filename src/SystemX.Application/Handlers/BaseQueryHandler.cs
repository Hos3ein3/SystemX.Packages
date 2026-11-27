using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.Application.Context;
using SystemX.Application.Errors;
using AppContext = SystemX.Application.Context.AppContext;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;
using SystemX.SharedKernel.Time;

namespace SystemX.Application.Handlers;

/// <summary>
/// Read-only base class for query handlers (no transactions, no <c>SaveChanges</c>).
/// </summary>
/// <typeparam name="TQuery">The query type.</typeparam>
/// <typeparam name="TResponse">The response value type on success.</typeparam>
public abstract class BaseQueryHandler<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    /// <summary>
    /// Initializes a new instance of <see cref="BaseQueryHandler{TQuery, TResponse}"/>.
    /// </summary>
    protected BaseQueryHandler(ILogger logger, IClock clock, AppContext appContext)
    {
        Logger = Guard.Against.Null(logger);
        Clock = Guard.Against.Null(clock);
        AppContext = Guard.Against.Null(appContext);
    }

    /// <summary>Gets the logger for this handler.</summary>
    protected ILogger Logger { get; }

    /// <summary>Gets the clock abstraction.</summary>
    protected IClock Clock { get; }

    /// <summary>Gets the ambient application execution context.</summary>
    protected AppContext AppContext { get; }

    /// <inheritdoc />
    public abstract ValueTask<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default);

    /// <summary>
    /// Executes a paginated query built from <paramref name="request"/> and <paramref name="fieldMap"/>
    /// and projects the results to <typeparamref name="TDto"/>.
    /// </summary>
    protected static async ValueTask<Result<PagedResult<TDto>>> ListAsync<TEntity, TDto>(
        IReadRepository<TEntity> repository,
        ListRequest request,
        FieldMap<TEntity> fieldMap,
        Func<TEntity, TDto> mapper,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, bool>>[] baseCriteria)
        where TEntity : class
    {
        Guard.Against.Null(repository);
        Guard.Against.Null(request);
        Guard.Against.Null(fieldMap);
        Guard.Against.Null(mapper);

        Result<ListSpecification<TEntity>> specResult = ListSpecification<TEntity>.From(request, fieldMap, baseCriteria);
        if (specResult.IsFailure)
        {
            return Result<PagedResult<TDto>>.Fail(specResult.GetErrors());
        }

        PagedResult<TEntity> page = await repository
            .PagedAsync(specResult.ValueOrThrow(), cancellationToken)
            .ConfigureAwait(false);

        return page.Map(mapper);
    }

    /// <summary>
    /// Executes a paginated query and returns a <see cref="ListResult{TDto}"/> including applied sorts, filters, and search.
    /// </summary>
    protected static async ValueTask<Result<ListResult<TDto>>> ListResultAsync<TEntity, TDto>(
        IReadRepository<TEntity> repository,
        ListRequest request,
        FieldMap<TEntity> fieldMap,
        Func<TEntity, TDto> mapper,
        CancellationToken cancellationToken = default,
        params Expression<Func<TEntity, bool>>[] baseCriteria)
        where TEntity : class
    {
        Result<PagedResult<TDto>> pagedResult = await ListAsync(
            repository,
            request,
            fieldMap,
            mapper,
            cancellationToken,
            baseCriteria).ConfigureAwait(false);

        if (pagedResult.IsFailure)
        {
            return Result<ListResult<TDto>>.Fail(pagedResult.GetErrors());
        }

        PagedResult<TDto> page = pagedResult.ValueOrThrow();
        return new ListResult<TDto>
        {
            Items = page.Items,
            PageNumber = page.PageNumber,
            PageSize = page.PageSize,
            TotalCount = page.TotalCount,
            Sorts = request.Sorts.ToArray(),
            Filters = request.Filters,
            Search = request.Search,
        };
    }

    /// <summary>
    /// Creates a standardized <see cref="ErrorType.NotFound"/> error.
    /// </summary>
    protected static Error NotFound(string entityName, object id)
        => ApplicationErrors.EntityNotFound(entityName, id);

    /// <summary>
    /// Clamps a <see cref="PageRequest"/> to valid bounds (page &gt;= 1, size 1..100).
    /// </summary>
    protected static PageRequest ClampPage(PageRequest? page)
        => page is null ? new PageRequest() : new PageRequest(page.PageNumber, page.PageSize);
}
