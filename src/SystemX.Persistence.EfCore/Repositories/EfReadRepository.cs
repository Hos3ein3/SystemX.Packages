using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.EfCore.Specifications;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Repositories;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;

namespace SystemX.Persistence.EfCore.Repositories;

/// <summary>
/// EF Core implementation of <see cref="IReadRepository{TEntity}"/> using <see cref="SpecificationEvaluator"/>
/// and <c>AsNoTracking</c> by default.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
public class EfReadRepository<TEntity> : IReadRepository<TEntity>
    where TEntity : class
{
    /// <summary>Gets the underlying <see cref="DbContext"/>.</summary>
    protected DbContext DbContext { get; }

    /// <summary>Gets the <see cref="DbSet{TEntity}"/> for <typeparamref name="TEntity"/>.</summary>
    protected DbSet<TEntity> DbSet { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="EfReadRepository{TEntity}"/>.
    /// </summary>
    public EfReadRepository(DbContext dbContext)
    {
        DbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        DbSet = dbContext.Set<TEntity>();
    }

    /// <inheritdoc />
    public virtual async ValueTask<TEntity?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default)
        where TId : notnull
        => await DbSet.FindAsync([id], cancellationToken).ConfigureAwait(false);

    /// <inheritdoc />
    public virtual async ValueTask<TEntity?> FirstOrDefaultAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default)
        => await SpecificationEvaluator.Default
            .GetQuery(DbSet, specification, defaultAsNoTracking: true)
            .FirstOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public virtual async ValueTask<TEntity?> SingleOrDefaultAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default)
        => await SpecificationEvaluator.Default
            .GetQuery(DbSet, specification, defaultAsNoTracking: true)
            .SingleOrDefaultAsync(cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public virtual async ValueTask<IReadOnlyList<TEntity>> ListAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default)
        => await SpecificationEvaluator.Default
            .GetQuery(DbSet, specification, defaultAsNoTracking: true)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public virtual async ValueTask<IReadOnlyList<TResult>> ListAsync<TResult>(
        ISpecification<TEntity, TResult> specification,
        CancellationToken cancellationToken = default)
        => await SpecificationEvaluator.Default
            .GetQuery(DbSet, specification, defaultAsNoTracking: true)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public virtual async ValueTask<long> CountAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default)
    {
        Specification<TEntity> countSpec = specification.ForCount();
        return await SpecificationEvaluator.Default
            .GetQuery(DbSet, countSpec, defaultAsNoTracking: true)
            .LongCountAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public virtual async ValueTask<bool> AnyAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default)
        => await SpecificationEvaluator.Default
            .GetQuery(DbSet, specification.ForCount(), defaultAsNoTracking: true)
            .AnyAsync(cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public virtual async ValueTask<PagedResult<TEntity>> PagedAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(specification);

        long totalCount = await CountAsync(specification, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<TEntity> items = await ListAsync(specification, cancellationToken).ConfigureAwait(false);

        int pageSize = specification.Take ?? PageRequest.DefaultPageSize;
        int skip = specification.Skip ?? 0;
        int pageNumber = pageSize > 0 ? (skip / pageSize) + 1 : 1;

        return new PagedResult<TEntity>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount,
        };
    }

    /// <summary>
    /// Executes a <see cref="ListRequest"/> validated against <paramref name="fieldMap"/> and returns a <see cref="PagedResult{TEntity}"/>.
    /// </summary>
    public virtual async ValueTask<Result<PagedResult<TEntity>>> ListAsync(
        ListRequest request,
        FieldMap<TEntity> fieldMap,
        CancellationToken cancellationToken = default)
    {
        Result<ListSpecification<TEntity>> specResult = ListSpecification<TEntity>.From(request, fieldMap);
        if (specResult.IsFailure)
        {
            return Result<PagedResult<TEntity>>.Fail(specResult.GetErrors());
        }

        return await PagedAsync(specResult.ValueOrThrow(), cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Streams entities matching <paramref name="specification"/> as an <see cref="IAsyncEnumerable{T}"/>.
    /// </summary>
    public virtual async IAsyncEnumerable<TEntity> StreamAsync(
        ISpecification<TEntity> specification,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await foreach (TEntity item in SpecificationEvaluator.Default
            .GetQuery(DbSet, specification, defaultAsNoTracking: true)
            .AsAsyncEnumerable()
            .WithCancellation(cancellationToken)
            .ConfigureAwait(false))
        {
            yield return item;
        }
    }
}
