using System;
using System.Linq.Expressions;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Base class for projected <see cref="ISpecification{T, TResult}"/> queries.
/// </summary>
/// <typeparam name="T">The source entity type.</typeparam>
/// <typeparam name="TResult">The projected result type.</typeparam>
public abstract class Specification<T, TResult> : Specification<T>, ISpecification<T, TResult>
{
    private Expression<Func<T, TResult>>? _selector;

    /// <inheritdoc />
    public Expression<Func<T, TResult>> Selector =>
        _selector ?? throw new InvalidOperationException(
            $"Selector has not been configured on {GetType().Name}. Call Select(...) in the constructor.");

    /// <summary>
    /// Configures the projection selector expression.
    /// </summary>
    protected Specification<T, TResult> Select(Expression<Func<T, TResult>> selector)
    {
        ArgumentNullException.ThrowIfNull(selector);
        _selector = selector;
        return this;
    }
}
