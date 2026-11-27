using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.EfCore.Extensions;
using SystemX.SharedKernel.Specifications;

namespace SystemX.Persistence.EfCore.Specifications;

/// <summary>
/// Evaluates <see cref="ISpecification{T}"/> and <see cref="ISpecification{T, TResult}"/>
/// instances against an <see cref="IQueryable{T}"/>.
/// </summary>
public sealed class SpecificationEvaluator : ISpecificationEvaluator
{
    private static readonly MethodInfo StringContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    /// <summary>Shared singleton instance.</summary>
    public static readonly SpecificationEvaluator Default = new();

    /// <summary>
    /// Applies criteria, search, includes, tracking, query-filter opt-outs, sorting, and paging to <paramref name="inputQuery"/>.
    /// </summary>
    public IQueryable<T> GetQuery<T>(
        IQueryable<T> inputQuery,
        ISpecification<T> specification,
        bool defaultAsNoTracking = true)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(inputQuery);
        ArgumentNullException.ThrowIfNull(specification);

        IQueryable<T> query = inputQuery;

        if (specification.AsNoTracking || defaultAsNoTracking)
        {
            query = query.AsNoTracking();
        }

        if (specification.IgnoreQueryFilters || specification.IncludeDeleted)
        {
            query = query.IgnoreQueryFilters();
        }

        foreach (Expression<Func<T, bool>> criterion in specification.Criteria)
        {
            query = query.Where(criterion);
        }

        if (!string.IsNullOrWhiteSpace(specification.SearchText) && specification.SearchFields.Count > 0)
        {
            query = ApplySearch(query, specification.SearchText, specification.SearchFields);
        }

        foreach (string includePath in specification.IncludePaths)
        {
            query = query.Include(includePath);
        }

        if (specification.Sorts.Count > 0)
        {
            query = QueryableExtensions.ApplySortSpecs(query, specification.Sorts);
        }

        if (specification.IsPagingEnabled)
        {
            if (specification.Skip.HasValue)
            {
                query = query.Skip(specification.Skip.Value);
            }

            if (specification.Take.HasValue)
            {
                query = query.Take(specification.Take.Value);
            }
        }

        return query;
    }

    /// <summary>
    /// Applies <paramref name="specification"/> including its projection <see cref="ISpecification{T, TResult}.Selector"/>.
    /// </summary>
    public IQueryable<TResult> GetQuery<T, TResult>(
        IQueryable<T> inputQuery,
        ISpecification<T, TResult> specification,
        bool defaultAsNoTracking = true)
        where T : class
        => GetQuery(inputQuery, (ISpecification<T>)specification, defaultAsNoTracking)
            .Select(specification.Selector);

    private static IQueryable<T> ApplySearch<T>(
        IQueryable<T> query,
        string searchText,
        IReadOnlyList<Expression<Func<T, string?>>> fields)
    {
        ParameterExpression param = Expression.Parameter(typeof(T), "s");
        Expression? combined = null;
        ConstantExpression textConst = Expression.Constant(searchText, typeof(string));

        foreach (Expression<Func<T, string?>> field in fields)
        {
            Expression rebound = new ParameterReplacer(field.Parameters[0], param).Visit(field.Body);
            Expression notNull = Expression.NotEqual(rebound, Expression.Constant(null, typeof(string)));
            Expression contains = Expression.Call(rebound, StringContainsMethod, textConst);
            Expression predicate = Expression.AndAlso(notNull, contains);

            combined = combined is null ? predicate : Expression.OrElse(combined, predicate);
        }

        return combined is null
            ? query
            : query.Where(Expression.Lambda<Func<T, bool>>(combined, param));
    }

    private sealed class ParameterReplacer(ParameterExpression oldParam, ParameterExpression newParam) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
            => node == oldParam ? newParam : base.VisitParameter(node);
    }
}
