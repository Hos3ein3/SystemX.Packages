using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using SystemX.SharedKernel.Querying;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Composition and count-view extension methods for <see cref="ISpecification{T}"/>.
/// </summary>
public static class SpecificationExtensions
{
    /// <summary>
    /// Combines two specifications using logical AND, returning a new immutable specification.
    /// </summary>
    public static Specification<T> And<T>(this ISpecification<T> left, ISpecification<T> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        Expression<Func<T, bool>>? leftExpr = CombineCriteria(left.Criteria);
        Expression<Func<T, bool>>? rightExpr = CombineCriteria(right.Criteria);

        Expression<Func<T, bool>>? combined = (leftExpr, rightExpr) switch
        {
            (not null, not null) => CombineWith(leftExpr, rightExpr, Expression.AndAlso),
            (not null, null) => leftExpr,
            (null, not null) => rightExpr,
            _ => null,
        };

        return new ComposedSpecification<T>(
            combined is null ? [] : [combined],
            left.Sorts.Count > 0 ? left.Sorts : right.Sorts,
            left.Skip ?? right.Skip,
            left.Take ?? right.Take,
            left.IncludePaths.Concat(right.IncludePaths).Distinct().ToArray(),
            left.AsNoTracking || right.AsNoTracking,
            left.IgnoreQueryFilters || right.IgnoreQueryFilters,
            left.IncludeHidden || right.IncludeHidden,
            left.IncludeArchived || right.IncludeArchived,
            left.IncludeDeleted || right.IncludeDeleted,
            left.SearchText ?? right.SearchText,
            left.SearchFields.Count > 0 ? left.SearchFields : right.SearchFields);
    }

    /// <summary>
    /// Combines two specifications using logical OR, returning a new immutable specification.
    /// </summary>
    public static Specification<T> Or<T>(this ISpecification<T> left, ISpecification<T> right)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);

        Expression<Func<T, bool>>? leftExpr = CombineCriteria(left.Criteria);
        Expression<Func<T, bool>>? rightExpr = CombineCriteria(right.Criteria);

        Expression<Func<T, bool>>? combined = (leftExpr, rightExpr) switch
        {
            (not null, not null) => CombineWith(leftExpr, rightExpr, Expression.OrElse),
            _ => null,
        };

        return new ComposedSpecification<T>(
            combined is null ? [] : [combined],
            left.Sorts.Count > 0 ? left.Sorts : right.Sorts,
            left.Skip ?? right.Skip,
            left.Take ?? right.Take,
            left.IncludePaths.Concat(right.IncludePaths).Distinct().ToArray(),
            left.AsNoTracking || right.AsNoTracking,
            left.IgnoreQueryFilters || right.IgnoreQueryFilters,
            left.IncludeHidden || right.IncludeHidden,
            left.IncludeArchived || right.IncludeArchived,
            left.IncludeDeleted || right.IncludeDeleted,
            left.SearchText ?? right.SearchText,
            left.SearchFields.Count > 0 ? left.SearchFields : right.SearchFields);
    }

    /// <summary>
    /// Negates the combined criteria of <paramref name="spec"/> using logical NOT, returning a new immutable specification.
    /// </summary>
    public static Specification<T> Not<T>(this ISpecification<T> spec)
    {
        ArgumentNullException.ThrowIfNull(spec);

        Expression<Func<T, bool>>? expr = CombineCriteria(spec.Criteria);
        Expression<Func<T, bool>> negated = expr is null
            ? _ => false
            : Expression.Lambda<Func<T, bool>>(Expression.Not(expr.Body), expr.Parameters[0]);

        return new ComposedSpecification<T>(
            [negated],
            spec.Sorts,
            spec.Skip,
            spec.Take,
            spec.IncludePaths,
            spec.AsNoTracking,
            spec.IgnoreQueryFilters,
            spec.IncludeHidden,
            spec.IncludeArchived,
            spec.IncludeDeleted,
            spec.SearchText,
            spec.SearchFields);
    }

    /// <summary>
    /// Returns a new specification with sorting and paging removed, suitable for count queries.
    /// </summary>
    public static Specification<T> ForCount<T>(this ISpecification<T> spec)
    {
        ArgumentNullException.ThrowIfNull(spec);

        return new ComposedSpecification<T>(
            spec.Criteria,
            sorts: [],
            skip: null,
            take: null,
            spec.IncludePaths,
            spec.AsNoTracking,
            spec.IgnoreQueryFilters,
            spec.IncludeHidden,
            spec.IncludeArchived,
            spec.IncludeDeleted,
            spec.SearchText,
            spec.SearchFields);
    }

    internal static Expression<Func<T, bool>>? CombineCriteria<T>(IReadOnlyList<Expression<Func<T, bool>>> criteria)
    {
        if (criteria.Count == 0)
        {
            return null;
        }

        Expression<Func<T, bool>> current = criteria[0];
        for (int i = 1; i < criteria.Count; i++)
        {
            current = CombineWith(current, criteria[i], Expression.AndAlso);
        }

        return current;
    }

    internal static Expression<Func<T, bool>> CombineWith<T>(
        Expression<Func<T, bool>> left,
        Expression<Func<T, bool>> right,
        Func<Expression, Expression, BinaryExpression> combiner)
    {
        ParameterExpression param = left.Parameters[0];
        Expression reboundRight = ParameterRebinder.ReplaceParameter(right.Body, right.Parameters[0], param);
        return Expression.Lambda<Func<T, bool>>(combiner(left.Body, reboundRight), param);
    }

    private sealed class ComposedSpecification<T> : Specification<T>
    {
        public ComposedSpecification(
            IReadOnlyList<Expression<Func<T, bool>>> criteria,
            IReadOnlyList<SortSpec<T>> sorts,
            int? skip,
            int? take,
            IReadOnlyList<string> includePaths,
            bool asNoTracking,
            bool ignoreQueryFilters,
            bool includeHidden,
            bool includeArchived,
            bool includeDeleted,
            string? searchText,
            IReadOnlyList<Expression<Func<T, string?>>> searchFields)
        {
            foreach (Expression<Func<T, bool>> criterion in criteria)
            {
                Where(criterion);
            }

            for (int i = 0; i < sorts.Count; i++)
            {
                SortSpec<T> sort = sorts[i];
                if (i == 0)
                {
                    if (sort.Direction == SortDirection.Ascending)
                    {
                        OrderBy(sort.KeySelector);
                    }
                    else
                    {
                        OrderByDescending(sort.KeySelector);
                    }
                }
                else
                {
                    if (sort.Direction == SortDirection.Ascending)
                    {
                        ThenBy(sort.KeySelector);
                    }
                    else
                    {
                        ThenByDescending(sort.KeySelector);
                    }
                }
            }

            if (skip.HasValue && take.HasValue)
            {
                Paginate(skip.Value, take.Value);
            }

            foreach (string path in includePaths)
            {
                Include(path);
            }

            if (asNoTracking)
            {
                UseNoTracking();
            }

            if (ignoreQueryFilters)
            {
                WithIgnoreQueryFilters();
            }

            if (includeHidden)
            {
                WithIncludeHidden();
            }

            if (includeArchived)
            {
                WithIncludeArchived();
            }

            if (includeDeleted)
            {
                WithIncludeDeleted();
            }

            if (!string.IsNullOrWhiteSpace(searchText) || searchFields.Count > 0)
            {
                Search(searchText, searchFields.ToArray());
            }
        }
    }

    private sealed class ParameterRebinder : ExpressionVisitor
    {
        private readonly ParameterExpression _oldParam;
        private readonly ParameterExpression _newParam;

        private ParameterRebinder(ParameterExpression oldParam, ParameterExpression newParam)
        {
            _oldParam = oldParam;
            _newParam = newParam;
        }

        public static Expression ReplaceParameter(Expression expression, ParameterExpression oldParam, ParameterExpression newParam)
            => oldParam == newParam ? expression : new ParameterRebinder(oldParam, newParam).Visit(expression);

        protected override Expression VisitParameter(ParameterExpression node)
            => node == _oldParam ? _newParam : base.VisitParameter(node);
    }
}
