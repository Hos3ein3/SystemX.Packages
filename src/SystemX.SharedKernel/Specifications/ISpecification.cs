using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Storage-neutral query specification describing criteria, sorting, paging, includes, search, and filter opt-outs.
/// Soft-delete, hidden, archived, and tenant filters are global filters applied by repository implementations;
/// specifications may opt out via <see cref="IncludeHidden"/>, <see cref="IncludeArchived"/>,
/// <see cref="IncludeDeleted"/>, or <see cref="IgnoreQueryFilters"/>.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public interface ISpecification<T>
{
    /// <summary>
    /// Gets the filter predicate expressions (combined with logical AND).
    /// </summary>
    IReadOnlyList<Expression<Func<T, bool>>> Criteria { get; }

    /// <summary>
    /// Gets the ordered list of sort specifications.
    /// </summary>
    IReadOnlyList<SortSpec<T>> Sorts { get; }

    /// <summary>
    /// Gets the number of items to skip when paging is enabled.
    /// </summary>
    int? Skip { get; }

    /// <summary>
    /// Gets the maximum number of items to take when paging is enabled.
    /// </summary>
    int? Take { get; }

    /// <summary>
    /// Gets a value indicating whether paging (<see cref="Skip"/> / <see cref="Take"/>) is enabled.
    /// </summary>
    bool IsPagingEnabled { get; }

    /// <summary>
    /// Gets the navigation property include paths.
    /// </summary>
    IReadOnlyList<string> IncludePaths { get; }

    /// <summary>
    /// Gets a value indicating whether change tracking should be disabled for the query.
    /// </summary>
    bool AsNoTracking { get; }

    /// <summary>
    /// Gets a value indicating whether all global query filters should be bypassed.
    /// </summary>
    bool IgnoreQueryFilters { get; }

    /// <summary>
    /// Gets a value indicating whether hidden entities (<c>IHiddenEntity</c>) should be included.
    /// </summary>
    bool IncludeHidden { get; }

    /// <summary>
    /// Gets a value indicating whether archived entities (<c>IArchivable</c>) should be included.
    /// </summary>
    bool IncludeArchived { get; }

    /// <summary>
    /// Gets a value indicating whether soft-deleted entities (<c>ISoftDelete</c>) should be included.
    /// </summary>
    bool IncludeDeleted { get; }

    /// <summary>
    /// Gets the free-text search term, if any.
    /// </summary>
    string? SearchText { get; }

    /// <summary>
    /// Gets the string fields targeted by <see cref="SearchText"/>.
    /// </summary>
    IReadOnlyList<Expression<Func<T, string?>>> SearchFields { get; }
}
