using System;
using System.Linq.Expressions;

namespace SystemX.SharedKernel.Specifications;

/// <summary>
/// Storage-neutral query specification that projects matching entities to <typeparamref name="TResult"/>.
/// </summary>
/// <typeparam name="T">The source entity type.</typeparam>
/// <typeparam name="TResult">The projected result type.</typeparam>
public interface ISpecification<T, TResult> : ISpecification<T>
{
    /// <summary>
    /// Gets the projection selector expression.
    /// </summary>
    Expression<Func<T, TResult>> Selector { get; }
}
