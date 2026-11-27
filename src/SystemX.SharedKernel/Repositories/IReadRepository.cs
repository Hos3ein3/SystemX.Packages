using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Specifications;

namespace SystemX.SharedKernel.Repositories;

/// <summary>
/// Storage-neutral read-only repository contract for querying entities via <see cref="ISpecification{T}"/>.
/// Global filters (soft-delete, hidden, archived, and tenant) are applied by repository implementations;
/// specifications may opt out via <see cref="ISpecification{T}.IncludeHidden"/>,
/// <see cref="ISpecification{T}.IncludeArchived"/>, <see cref="ISpecification{T}.IncludeDeleted"/>,
/// or <see cref="ISpecification{T}.IgnoreQueryFilters"/>.
/// </summary>
/// <typeparam name="TEntity">The entity type.</typeparam>
public interface IReadRepository<TEntity>
    where TEntity : class
{
    /// <summary>
    /// Gets an entity by its identifier, or <see langword="null"/> if not found.
    /// </summary>
    ValueTask<TEntity?> GetByIdAsync<TId>(TId id, CancellationToken cancellationToken = default)
        where TId : notnull;

    /// <summary>
    /// Returns the first entity matching <paramref name="specification"/>, or <see langword="null"/>.
    /// </summary>
    ValueTask<TEntity?> FirstOrDefaultAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns the single entity matching <paramref name="specification"/>, or <see langword="null"/>.
    /// </summary>
    ValueTask<TEntity?> SingleOrDefaultAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all entities matching <paramref name="specification"/>.
    /// </summary>
    ValueTask<IReadOnlyList<TEntity>> ListAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Lists all projected results matching <paramref name="specification"/>.
    /// </summary>
    ValueTask<IReadOnlyList<TResult>> ListAsync<TResult>(
        ISpecification<TEntity, TResult> specification,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Counts entities matching <paramref name="specification"/>.
    /// </summary>
    ValueTask<long> CountAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Determines whether any entity matches <paramref name="specification"/>.
    /// </summary>
    ValueTask<bool> AnyAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Returns a <see cref="PagedResult{T}"/> of entities matching <paramref name="specification"/>.
    /// </summary>
    ValueTask<PagedResult<TEntity>> PagedAsync(
        ISpecification<TEntity> specification,
        CancellationToken cancellationToken = default);
}
