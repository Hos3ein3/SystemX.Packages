using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.Pipeline;

/// <summary>
/// Helper for constructing failed <see cref="Result"/> or <see cref="Result{T}"/> instances for any generic <c>TResponse</c>.
/// </summary>
public static class PipelineResultHelper
{
    /// <summary>
    /// Attempts to construct a failed <typeparamref name="TResponse"/> (<see cref="Result"/> or <see cref="Result{T}"/>)
    /// containing <paramref name="errors"/>.
    /// </summary>
    public static bool TryCreateFailure<TResponse>(
        IEnumerable<Error> errors,
        [MaybeNullWhen(false)] out TResponse response)
    {
        ArgumentNullException.ThrowIfNull(errors);

        if (typeof(TResponse) == typeof(Result))
        {
            response = (TResponse)(object)Result.Fail(errors);
            return true;
        }

        if (typeof(TResponse).IsGenericType && typeof(TResponse).GetGenericTypeDefinition() == typeof(Result<>))
        {
            MethodInfo? failMethod = typeof(TResponse).GetMethod(
                nameof(Result<object>.Fail),
                BindingFlags.Public | BindingFlags.Static,
                [typeof(IEnumerable<Error>)]);

            if (failMethod is not null)
            {
                object? created = failMethod.Invoke(null, [errors]);
                if (created is TResponse typed)
                {
                    response = typed;
                    return true;
                }
            }
        }

        response = default;
        return false;
    }
}
