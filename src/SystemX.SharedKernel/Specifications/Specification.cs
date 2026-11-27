using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using SystemX.SharedKernel.Querying;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Base class for building storage-neutral <see cref="ISpecification{T}"/> queries using a fluent builder API.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public abstract class Specification<T> : ISpecification<T>
{
    private readonly List<Expression<Func<T, bool>>> _criteria = [];
    private readonly List<SortSpec<T>> _sorts = [];
    private readonly List<string> _includePaths = [];
    private readonly List<Expression<Func<T, string?>>> _searchFields = [];

    /// <inheritdoc />
    public IReadOnlyList<Expression<Func<T, bool>>> Criteria => _criteria.AsReadOnly();

    /// <inheritdoc />
    public IReadOnlyList<SortSpec<T>> Sorts => _sorts.AsReadOnly();

    /// <inheritdoc />
    public int? Skip { get; private set; }

    /// <inheritdoc />
    public int? Take { get; private set; }

    /// <inheritdoc />
    public bool IsPagingEnabled => Skip.HasValue || Take.HasValue;

    /// <inheritdoc />
    public IReadOnlyList<string> IncludePaths => _includePaths.AsReadOnly();

    /// <inheritdoc />
    public bool AsNoTracking { get; private set; }

    /// <inheritdoc />
    public bool IgnoreQueryFilters { get; private set; }

    /// <inheritdoc />
    public bool IncludeHidden { get; private set; }

    /// <inheritdoc />
    public bool IncludeArchived { get; private set; }

    /// <inheritdoc />
    public bool IncludeDeleted { get; private set; }

    /// <inheritdoc />
    public string? SearchText { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<Expression<Func<T, string?>>> SearchFields => _searchFields.AsReadOnly();

    /// <summary>
    /// Adds a filter criterion to the specification.
    /// </summary>
    protected Specification<T> Where(Expression<Func<T, bool>> criterion)
    {
        ArgumentNullException.ThrowIfNull(criterion);
        _criteria.Add(criterion);
        return this;
    }

    /// <summary>
    /// Sets the primary ascending sort key.
    /// </summary>
    protected Specification<T> OrderBy(Expression<Func<T, object>> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _sorts.Clear();
        _sorts.Add(new SortSpec<T>(keySelector, SortDirection.Ascending, 0));
        return this;
    }

    /// <summary>
    /// Sets the primary descending sort key.
    /// </summary>
    protected Specification<T> OrderByDescending(Expression<Func<T, object>> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _sorts.Clear();
        _sorts.Add(new SortSpec<T>(keySelector, SortDirection.Descending, 0));
        return this;
    }

    /// <summary>
    /// Appends a secondary ascending sort key.
    /// </summary>
    protected Specification<T> ThenBy(Expression<Func<T, object>> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _sorts.Add(new SortSpec<T>(keySelector, SortDirection.Ascending, _sorts.Count));
        return this;
    }

    /// <summary>
    /// Appends a secondary descending sort key.
    /// </summary>
    protected Specification<T> ThenByDescending(Expression<Func<T, object>> keySelector)
    {
        ArgumentNullException.ThrowIfNull(keySelector);
        _sorts.Add(new SortSpec<T>(keySelector, SortDirection.Descending, _sorts.Count));
        return this;
    }

    /// <summary>
    /// Configures pagination using a <see cref="PageRequest"/>.
    /// </summary>
    protected Specification<T> Paginate(PageRequest pageRequest)
    {
        ArgumentNullException.ThrowIfNull(pageRequest);
        Skip = pageRequest.Skip;
        Take = pageRequest.PageSize;
        return this;
    }

    /// <summary>
    /// Configures pagination using explicit <paramref name="skip"/> and <paramref name="take"/> values.
    /// </summary>
    protected Specification<T> Paginate(int skip, int take)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(skip);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(take);
        Skip = skip;
        Take = take;
        return this;
    }

    /// <summary>
    /// Configures free-text search over the specified string fields.
    /// </summary>
    protected Specification<T> Search(string? text, params Expression<Func<T, string?>>[] fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        SearchText = string.IsNullOrWhiteSpace(text) ? null : text.Trim();
        _searchFields.Clear();
        _searchFields.AddRange(fields);
        return this;
    }

    /// <summary>
    /// Adds a navigation property include path.
    /// </summary>
    protected Specification<T> Include(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        _includePaths.Add(path);
        return this;
    }

    /// <summary>
    /// Configures whether change tracking is disabled.
    /// </summary>
    protected Specification<T> UseNoTracking(bool enabled = true)
    {
        AsNoTracking = enabled;
        return this;
    }

    /// <summary>
    /// Configures whether all global query filters are bypassed.
    /// </summary>
    protected Specification<T> WithIgnoreQueryFilters(bool ignore = true)
    {
        IgnoreQueryFilters = ignore;
        return this;
    }

    /// <summary>
    /// Configures whether hidden entities (<c>IHiddenEntity</c>) are included.
    /// </summary>
    protected Specification<T> WithIncludeHidden(bool include = true)
    {
        IncludeHidden = include;
        return this;
    }

    /// <summary>
    /// Configures whether archived entities (<c>IArchivable</c>) are included.
    /// </summary>
    protected Specification<T> WithIncludeArchived(bool include = true)
    {
        IncludeArchived = include;
        return this;
    }

    /// <summary>
    /// Configures whether soft-deleted entities (<c>ISoftDelete</c>) are included.
    /// </summary>
    protected Specification<T> WithIncludeDeleted(bool include = true)
    {
        IncludeDeleted = include;
        return this;
    }

    /// <summary>
    /// Returns a new immutable specification with this specification's criteria combined with <paramref name="other"/> via logical AND.
    /// </summary>
    public Specification<T> And(ISpecification<T> other) => SpecificationExtensions.And(this, other);

    /// <summary>
    /// Returns a new immutable specification with this specification's criteria combined with <paramref name="other"/> via logical OR.
    /// </summary>
    public Specification<T> Or(ISpecification<T> other) => SpecificationExtensions.Or(this, other);

    /// <summary>
    /// Returns a new immutable specification with the combined criteria negated via logical NOT.
    /// </summary>
    public Specification<T> Not() => SpecificationExtensions.Not(this);

    /// <summary>
    /// Returns a view of this specification without sorting or paging, suitable for count queries.
    /// </summary>
    public Specification<T> ForCount() => SpecificationExtensions.ForCount(this);
}
