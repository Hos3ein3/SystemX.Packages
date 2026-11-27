using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Exceptions;

/// <summary>
/// Runs all registered <see cref="IExceptionToErrorMapper"/> instances in order until one maps the exception.
/// </summary>
public sealed class CompositeExceptionToErrorMapper : IExceptionToErrorMapper
{
    private readonly IReadOnlyList<IExceptionToErrorMapper> _mappers;

    /// <summary>
    /// Initializes a new instance of <see cref="CompositeExceptionToErrorMapper"/>.
    /// </summary>
    /// <param name="mappers">The registered exception mappers.</param>
    public CompositeExceptionToErrorMapper(IEnumerable<IExceptionToErrorMapper> mappers)
    {
        ArgumentNullException.ThrowIfNull(mappers);
        _mappers = mappers.ToArray();
    }

    /// <inheritdoc />
    public bool TryMap(Exception exception, [MaybeNullWhen(false)] out Error error)
    {
        ArgumentNullException.ThrowIfNull(exception);

        foreach (IExceptionToErrorMapper mapper in _mappers)
        {
            if (mapper.TryMap(exception, out error))
            {
                return true;
            }
        }

        error = null;
        return false;
    }
}
