using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Whitelist mapping public field names to entity property expressions, controlling sortability and filterability.
/// </summary>
/// <typeparam name="T">The entity type.</typeparam>
public sealed class FieldMap<T>
{
    private readonly Dictionary<string, FieldEntry> _entries = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Registers a public field name mapped to <paramref name="property"/>.
    /// </summary>
    /// <param name="publicName">The public field name exposed to API callers.</param>
    /// <param name="property">The entity property selector expression.</param>
    /// <param name="sortable">Whether sorting by this field is allowed.</param>
    /// <param name="filterable">Whether filtering on this field is allowed.</param>
    /// <param name="valueType">Optional explicit CLR value type (inferred from <paramref name="property"/> when omitted).</param>
    /// <returns>This <see cref="FieldMap{T}"/> for fluent chaining.</returns>
    public FieldMap<T> Register(
        string publicName,
        Expression<Func<T, object>> property,
        bool sortable = true,
        bool filterable = true,
        Type? valueType = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(publicName);
        ArgumentNullException.ThrowIfNull(property);

        Expression body = UnwrapConvert(property.Body);
        Type resolvedType = valueType ?? body.Type;

        _entries[publicName] = new FieldEntry(publicName, property, body, resolvedType, sortable, filterable);
        return this;
    }

    internal bool TryGet(string publicName, [MaybeNullWhen(false)] out FieldEntry entry)
        => _entries.TryGetValue(publicName, out entry);

    internal static Expression UnwrapConvert(Expression expression)
    {
        while (expression is UnaryExpression { NodeType: ExpressionType.Convert or ExpressionType.ConvertChecked } unary)
        {
            expression = unary.Operand;
        }

        return expression;
    }

    internal sealed record FieldEntry(
        string PublicName,
        Expression<Func<T, object>> KeySelector,
        Expression UnwrappedBody,
        Type ValueType,
        bool Sortable,
        bool Filterable);
}
