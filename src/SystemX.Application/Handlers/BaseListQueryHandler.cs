using System;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SystemX.Application.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;
using SystemX.SharedKernel.Time;
using AppContext = SystemX.Application.Context.AppContext;

namespace SystemX.Application.Handlers;

/// <summary>
/// Streamlined base class for list queries: subclasses provide only <see cref="FieldMap"/>,
/// optional <see cref="GetBaseCriteria"/>, <see cref="GetListRequest"/>, and <see cref="MapToDto"/>.
/// </summary>
/// <typeparam name="TQuery">The query type.</typeparam>
/// <typeparam name="TEntity">The entity type.</typeparam>
/// <typeparam name="TDto">The projected DTO type.</typeparam>
public abstract class BaseListQueryHandler<TQuery, TEntity, TDto> : BaseQueryHandler<TQuery, PagedResult<TDto>>
    where TQuery : IQuery<PagedResult<TDto>>
    where TEntity : class
{
    private readonly IReadRepository<TEntity> _repository;

    /// <summary>
    /// Initializes a new instance of <see cref="BaseListQueryHandler{TQuery, TEntity, TDto}"/>.
    /// </summary>
    protected BaseListQueryHandler(
        ILogger logger,
        IClock clock,
        AppContext appContext,
        IReadRepository<TEntity> repository)
        : base(logger, clock, appContext)
    {
        _repository = Guard.Against.Null(repository);
    }

    /// <summary>Gets the whitelisted field map for sorting and filtering <typeparamref name="TEntity"/>.</summary>
    protected abstract FieldMap<TEntity> FieldMap { get; }

    /// <summary>Extracts the <see cref="ListRequest"/> from <paramref name="query"/>.</summary>
    protected abstract ListRequest GetListRequest(TQuery query);

    /// <summary>Maps an entity instance to <typeparamref name="TDto"/>.</summary>
    protected abstract TDto MapToDto(TEntity entity);

    /// <summary>Returns optional base filter criteria always applied to the list query.</summary>
    protected virtual Expression<Func<TEntity, bool>>[] GetBaseCriteria(TQuery query) => [];

    /// <inheritdoc />
    public sealed override ValueTask<Result<PagedResult<TDto>>> HandleAsync(
        TQuery query,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(query);
        ListRequest request = GetListRequest(query);
        Expression<Func<TEntity, bool>>[] baseCriteria = GetBaseCriteria(query);
        return ListAsync(_repository, request, FieldMap, MapToDto, cancellationToken, baseCriteria);
    }
}
