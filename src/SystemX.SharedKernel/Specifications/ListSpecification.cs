using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// A <see cref="Specification{T}"/> constructed and validated from a <see cref="ListRequest"/> and a <see cref="FieldMap{T}"/>.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public sealed class ListSpecification<T> : Specification<T>
{
    private static readonly MethodInfo StringContainsMethod =
        typeof(string).GetMethod(nameof(string.Contains), [typeof(string)])!;

    private static readonly MethodInfo StringStartsWithMethod =
        typeof(string).GetMethod(nameof(string.StartsWith), [typeof(string)])!;

    private static readonly MethodInfo StringEndsWithMethod =
        typeof(string).GetMethod(nameof(string.EndsWith), [typeof(string)])!;

    private ListSpecification()
    {
    }

    /// <summary>
    /// Builds a validated <see cref="ListSpecification{T}"/> from <paramref name="request"/> using <paramref name="map"/>.
    /// Unknown or disallowed fields and invalid filter values produce <see cref="ErrorType.Validation"/> errors.
    /// </summary>
    public static Result<ListSpecification<T>> From(
        ListRequest request,
        FieldMap<T> map,
        params Expression<Func<T, bool>>[] baseCriteria)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(baseCriteria);

        List<Error> errors = [];
        ListSpecification<T> spec = new();

        foreach (Expression<Func<T, bool>> criterion in baseCriteria)
        {
            if (criterion is not null)
            {
                spec.Where(criterion);
            }
        }

        if (request.Filters is not null)
        {
            ParameterExpression param = Expression.Parameter(typeof(T), "x");
            Expression? filterExpr = BuildGroupExpression(request.Filters, map, param, errors);
            if (filterExpr is not null)
            {
                spec.Where(Expression.Lambda<Func<T, bool>>(filterExpr, param));
            }
        }

        bool hasIdSort = false;
        int sortIndex = 0;
        foreach (SortDescriptor sort in request.Sorts)
        {
            if (!map.TryGet(sort.Field, out FieldMap<T>.FieldEntry? entry))
            {
                errors.Add(Error.Validation(
                    ErrorCodes.Common.Validation,
                    $"Sort field '{sort.Field}' is not recognized."));
                continue;
            }

            if (!entry.Sortable)
            {
                errors.Add(Error.Validation(
                    ErrorCodes.Common.Validation,
                    $"Field '{sort.Field}' is not sortable."));
                continue;
            }

            if (string.Equals(entry.PublicName, "Id", StringComparison.OrdinalIgnoreCase))
            {
                hasIdSort = true;
            }

            ApplySort(spec, entry.KeySelector, sort.Direction, sortIndex++);
        }

        if (!hasIdSort)
        {
            Expression<Func<T, object>>? idSelector = TryGetIdSelector(map);
            if (idSelector is not null)
            {
                ApplySort(spec, idSelector, SortDirection.Ascending, sortIndex);
            }
        }

        if (errors.Count > 0)
        {
            return Result<ListSpecification<T>>.Fail(errors);
        }

        spec.Paginate(request.Page);
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            spec.Search(request.Search);
        }

        return spec;
    }

    private static void ApplySort(
        ListSpecification<T> spec,
        Expression<Func<T, object>> keySelector,
        SortDirection direction,
        int index)
    {
        if (index == 0)
        {
            if (direction == SortDirection.Ascending)
            {
                spec.OrderBy(keySelector);
            }
            else
            {
                spec.OrderByDescending(keySelector);
            }
        }
        else
        {
            if (direction == SortDirection.Ascending)
            {
                spec.ThenBy(keySelector);
            }
            else
            {
                spec.ThenByDescending(keySelector);
            }
        }
    }

    private static Expression<Func<T, object>>? TryGetIdSelector(FieldMap<T> map)
    {
        if (map.TryGet("Id", out FieldMap<T>.FieldEntry? idEntry) && idEntry.Sortable)
        {
            return idEntry.KeySelector;
        }

        PropertyInfo? idProp = typeof(T).GetProperty("Id", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
        if (idProp is null || !idProp.CanRead)
        {
            return null;
        }

        ParameterExpression param = Expression.Parameter(typeof(T), "x");
        Expression access = Expression.Property(param, idProp);
        if (idProp.PropertyType.IsValueType)
        {
            access = Expression.Convert(access, typeof(object));
        }

        return Expression.Lambda<Func<T, object>>(access, param);
    }

    private static Expression? BuildGroupExpression(
        FilterGroup group,
        FieldMap<T> map,
        ParameterExpression param,
        List<Error> errors)
    {
        List<Expression> parts = [];

        foreach (FilterDescriptor filter in group.Filters)
        {
            Expression? expr = BuildFilterExpression(filter, map, param, errors);
            if (expr is not null)
            {
                parts.Add(expr);
            }
        }

        foreach (FilterGroup child in group.Groups)
        {
            Expression? expr = BuildGroupExpression(child, map, param, errors);
            if (expr is not null)
            {
                parts.Add(expr);
            }
        }

        if (parts.Count == 0)
        {
            return null;
        }

        Func<Expression, Expression, BinaryExpression> combiner =
            group.Logic == FilterLogic.Or ? Expression.OrElse : Expression.AndAlso;

        Expression current = parts[0];
        for (int i = 1; i < parts.Count; i++)
        {
            current = combiner(current, parts[i]);
        }

        return current;
    }

    private static Expression? BuildFilterExpression(
        FilterDescriptor filter,
        FieldMap<T> map,
        ParameterExpression param,
        List<Error> errors)
    {
        if (!map.TryGet(filter.Field, out FieldMap<T>.FieldEntry? entry))
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Filter field '{filter.Field}' is not recognized."));
            return null;
        }

        if (!entry.Filterable)
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Field '{filter.Field}' is not filterable."));
            return null;
        }

        Expression memberExpr = RebindParameter(entry.UnwrappedBody, entry.KeySelector.Parameters[0], param);
        Type targetType = entry.ValueType;
        bool isNullable = !targetType.IsValueType || Nullable.GetUnderlyingType(targetType) is not null;

        switch (filter.Operator)
        {
            case FilterOperator.IsNull:
                if (!isNullable)
                {
                    errors.Add(Error.Validation(ErrorCodes.Common.Validation, $"Field '{filter.Field}' is not nullable."));
                    return null;
                }

                return Expression.Equal(memberExpr, Expression.Constant(null, memberExpr.Type));

            case FilterOperator.IsNotNull:
                if (!isNullable)
                {
                    errors.Add(Error.Validation(ErrorCodes.Common.Validation, $"Field '{filter.Field}' is not nullable."));
                    return null;
                }

                return Expression.NotEqual(memberExpr, Expression.Constant(null, memberExpr.Type));

            case FilterOperator.Contains:
            case FilterOperator.StartsWith:
            case FilterOperator.EndsWith:
                return BuildStringMethodExpression(filter, memberExpr, targetType, errors);

            case FilterOperator.In:
                return BuildInExpression(filter, memberExpr, targetType, errors);

            case FilterOperator.Between:
                return BuildBetweenExpression(filter, memberExpr, targetType, errors);

            case FilterOperator.Equals:
            case FilterOperator.NotEquals:
            case FilterOperator.GreaterThan:
            case FilterOperator.GreaterThanOrEqual:
            case FilterOperator.LessThan:
            case FilterOperator.LessThanOrEqual:
                return BuildComparisonExpression(filter, memberExpr, targetType, errors);

            default:
                errors.Add(Error.Validation(ErrorCodes.Common.Validation, $"Unsupported filter operator '{filter.Operator}'."));
                return null;
        }
    }

    private static Expression? BuildStringMethodExpression(
        FilterDescriptor filter,
        Expression memberExpr,
        Type targetType,
        List<Error> errors)
    {
        if (targetType != typeof(string))
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Operator '{filter.Operator}' is only valid for string fields, not '{filter.Field}'."));
            return null;
        }

        if (!TryConvertValue(filter.Value, typeof(string), out object? converted) || converted is not string text)
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Filter '{filter.Field}' requires a non-null string value for '{filter.Operator}'."));
            return null;
        }

        MethodInfo method = filter.Operator switch
        {
            FilterOperator.Contains => StringContainsMethod,
            FilterOperator.StartsWith => StringStartsWithMethod,
            _ => StringEndsWithMethod,
        };

        Expression notNull = Expression.NotEqual(memberExpr, Expression.Constant(null, typeof(string)));
        Expression call = Expression.Call(memberExpr, method, Expression.Constant(text, typeof(string)));
        return Expression.AndAlso(notNull, call);
    }

    private static Expression? BuildInExpression(
        FilterDescriptor filter,
        Expression memberExpr,
        Type targetType,
        List<Error> errors)
    {
        if (filter.Value is null || filter.Value is string || filter.Value is not IEnumerable enumerable)
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Operator 'In' for field '{filter.Field}' requires a collection of values."));
            return null;
        }

        Type elementType = Nullable.GetUnderlyingType(targetType) ?? targetType;
        IList typedList = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(elementType))!;

        foreach (object? item in enumerable)
        {
            if (!TryConvertValue(item, elementType, out object? converted) || converted is null)
            {
                errors.Add(Error.Validation(
                    ErrorCodes.Common.Validation,
                    $"Invalid value '{item}' for field '{filter.Field}' of type {elementType.Name}."));
                return null;
            }

            typedList.Add(converted);
        }

        if (typedList.Count == 0)
        {
            return Expression.Constant(false);
        }

        MethodInfo containsMethod = typedList.GetType().GetMethod(nameof(IList.Contains))!;
        Type? underlying = Nullable.GetUnderlyingType(memberExpr.Type);

        if (underlying is not null)
        {
            Expression hasValue = Expression.Property(memberExpr, "HasValue");
            Expression valueProp = Expression.Property(memberExpr, "Value");
            Expression containsCall = Expression.Call(Expression.Constant(typedList), containsMethod, valueProp);
            return Expression.AndAlso(hasValue, containsCall);
        }

        return Expression.Call(Expression.Constant(typedList), containsMethod, memberExpr);
    }

    private static Expression? BuildBetweenExpression(
        FilterDescriptor filter,
        Expression memberExpr,
        Type targetType,
        List<Error> errors)
    {
        if (!TryConvertValue(filter.Value, targetType, out object? low) ||
            !TryConvertValue(filter.SecondValue, targetType, out object? high) ||
            low is null ||
            high is null)
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Operator 'Between' for field '{filter.Field}' requires valid lower and upper values."));
            return null;
        }

        Expression? gte = BuildRelational(ExpressionType.GreaterThanOrEqual, memberExpr, low, filter.Field, errors);
        Expression? lte = BuildRelational(ExpressionType.LessThanOrEqual, memberExpr, high, filter.Field, errors);
        return gte is not null && lte is not null ? Expression.AndAlso(gte, lte) : null;
    }

    private static Expression? BuildComparisonExpression(
        FilterDescriptor filter,
        Expression memberExpr,
        Type targetType,
        List<Error> errors)
    {
        if (!TryConvertValue(filter.Value, targetType, out object? converted))
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Invalid value '{filter.Value}' for field '{filter.Field}'."));
            return null;
        }

        if (filter.Operator is FilterOperator.Equals or FilterOperator.NotEquals)
        {
            Expression constant = Expression.Constant(converted, memberExpr.Type);
            return filter.Operator == FilterOperator.Equals
                ? Expression.Equal(memberExpr, constant)
                : Expression.NotEqual(memberExpr, constant);
        }

        if (converted is null)
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Operator '{filter.Operator}' for field '{filter.Field}' requires a non-null value."));
            return null;
        }

        ExpressionType exprType = filter.Operator switch
        {
            FilterOperator.GreaterThan => ExpressionType.GreaterThan,
            FilterOperator.GreaterThanOrEqual => ExpressionType.GreaterThanOrEqual,
            FilterOperator.LessThan => ExpressionType.LessThan,
            FilterOperator.LessThanOrEqual => ExpressionType.LessThanOrEqual,
            _ => throw new InvalidOperationException(),
        };

        return BuildRelational(exprType, memberExpr, converted, filter.Field, errors);
    }

    private static Expression? BuildRelational(
        ExpressionType comparisonType,
        Expression memberExpr,
        object value,
        string fieldName,
        List<Error> errors)
    {
        Type nonNullType = Nullable.GetUnderlyingType(memberExpr.Type) ?? memberExpr.Type;
        if (nonNullType == typeof(string))
        {
            MethodInfo compareMethod = typeof(string).GetMethod(
                nameof(string.Compare),
                [typeof(string), typeof(string), typeof(StringComparison)])!;

            Expression compareCall = Expression.Call(
                compareMethod,
                memberExpr,
                Expression.Constant((string)value, typeof(string)),
                Expression.Constant(StringComparison.Ordinal));

            return Expression.MakeBinary(comparisonType, compareCall, Expression.Constant(0));
        }

        try
        {
            Expression constant = Expression.Constant(value, memberExpr.Type);
            return Expression.MakeBinary(comparisonType, memberExpr, constant);
        }
        catch (InvalidOperationException)
        {
            errors.Add(Error.Validation(
                ErrorCodes.Common.Validation,
                $"Field '{fieldName}' does not support relational comparison."));
            return null;
        }
    }

    private static bool TryConvertValue(object? raw, Type targetType, out object? converted)
    {
        Type? underlying = Nullable.GetUnderlyingType(targetType);
        Type nonNullType = underlying ?? targetType;

        if (raw is null)
        {
            converted = null;
            return !targetType.IsValueType || underlying is not null;
        }

        if (nonNullType.IsInstanceOfType(raw))
        {
            converted = raw;
            return true;
        }

        if (raw is string str)
        {
            if (nonNullType == typeof(string))
            {
                converted = str;
                return true;
            }

            if (nonNullType == typeof(Guid))
            {
                bool ok = Guid.TryParse(str, out Guid g);
                converted = g;
                return ok;
            }

            if (nonNullType == typeof(DateTimeOffset))
            {
                bool ok = DateTimeOffset.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTimeOffset dto);
                converted = dto;
                return ok;
            }

            if (nonNullType == typeof(DateTime))
            {
                bool ok = DateTime.TryParse(str, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out DateTime dt);
                converted = dt;
                return ok;
            }

            if (nonNullType == typeof(DateOnly))
            {
                bool ok = DateOnly.TryParse(str, CultureInfo.InvariantCulture, out DateOnly d);
                converted = d;
                return ok;
            }

            if (nonNullType == typeof(TimeOnly))
            {
                bool ok = TimeOnly.TryParse(str, CultureInfo.InvariantCulture, out TimeOnly t);
                converted = t;
                return ok;
            }

            if (nonNullType.IsEnum)
            {
                bool ok = Enum.TryParse(nonNullType, str, ignoreCase: true, out object? enumVal);
                converted = enumVal;
                return ok;
            }
        }

        if (nonNullType.IsEnum && raw is IConvertible)
        {
            try
            {
                object underlyingVal = Convert.ChangeType(raw, Enum.GetUnderlyingType(nonNullType), CultureInfo.InvariantCulture);
                converted = Enum.ToObject(nonNullType, underlyingVal);
                return true;
            }
            catch
            {
                converted = null;
                return false;
            }
        }

        if (raw is IConvertible && typeof(IConvertible).IsAssignableFrom(nonNullType))
        {
            try
            {
                converted = Convert.ChangeType(raw, nonNullType, CultureInfo.InvariantCulture);
                return true;
            }
            catch
            {
                converted = null;
                return false;
            }
        }

        converted = null;
        return false;
    }

    private static Expression RebindParameter(Expression expr, ParameterExpression oldParam, ParameterExpression newParam)
        => oldParam == newParam ? expr : new ParameterReplacer(oldParam, newParam).Visit(expr);

    private sealed class ParameterReplacer(ParameterExpression oldParam, ParameterExpression newParam) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node)
            => node == oldParam ? newParam : base.VisitParameter(node);
    }
}
