using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace SystemX.SharedKernel.Results;

/// <summary>
/// Functional and convenience extension methods for <see cref="Result"/> and <see cref="Result{T}"/>.
/// </summary>
public static class ResultExtensions
{
    /// <summary>
    /// Attempts to extract the success value from a <see cref="Result{T}"/>.
    /// </summary>
    public static bool TryGetValue<T>(this Result<T> result, [MaybeNullWhen(false)] out T value)
    {
        if (result.Value is Ok<T> ok)
        {
            value = ok.Value;
            return true;
        }

        value = default;
        return false;
    }

    /// <summary>
    /// Extracts the errors from a failed <see cref="Result"/>, or returns an empty list on success.
    /// </summary>
    public static IReadOnlyList<Error> GetErrors(this Result result)
        => result.Value is Failure failure ? failure.Errors : [];

    /// <summary>
    /// Extracts the errors from a failed <see cref="Result{T}"/>, or returns an empty list on success.
    /// </summary>
    public static IReadOnlyList<Error> GetErrors<T>(this Result<T> result)
        => result.Value is Failure failure ? failure.Errors : [];

    /// <summary>
    /// Pattern-matches a <see cref="Result"/> into a value of type <typeparamref name="TOut"/>.
    /// </summary>
    public static TOut Match<TOut>(
        this Result result,
        Func<TOut> onSuccess,
        Func<IReadOnlyList<Error>, TOut> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return result.Value switch
        {
            Ok => onSuccess(),
            Failure f => onFailure(f.Errors),
            _ => throw new InvalidOperationException("Unrecognized Result union state."),
        };
    }

    /// <summary>
    /// Pattern-matches a <see cref="Result{T}"/> into a value of type <typeparamref name="TOut"/>.
    /// </summary>
    public static TOut Match<T, TOut>(
        this Result<T> result,
        Func<T, TOut> onSuccess,
        Func<IReadOnlyList<Error>, TOut> onFailure)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return result.Value switch
        {
            Ok<T> ok => onSuccess(ok.Value),
            Failure f => onFailure(f.Errors),
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Asynchronously pattern-matches a <see cref="Result"/> into a value of type <typeparamref name="TOut"/>.
    /// </summary>
    public static ValueTask<TOut> MatchAsync<TOut>(
        this Result result,
        Func<CancellationToken, ValueTask<TOut>> onSuccess,
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<TOut>> onFailure,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return result.Value switch
        {
            Ok => onSuccess(cancellationToken),
            Failure f => onFailure(f.Errors, cancellationToken),
            _ => throw new InvalidOperationException("Unrecognized Result union state."),
        };
    }

    /// <summary>
    /// Asynchronously pattern-matches a <see cref="Result{T}"/> into a value of type <typeparamref name="TOut"/>.
    /// </summary>
    public static ValueTask<TOut> MatchAsync<T, TOut>(
        this Result<T> result,
        Func<T, CancellationToken, ValueTask<TOut>> onSuccess,
        Func<IReadOnlyList<Error>, CancellationToken, ValueTask<TOut>> onFailure,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(onSuccess);
        ArgumentNullException.ThrowIfNull(onFailure);

        return result.Value switch
        {
            Ok<T> ok => onSuccess(ok.Value, cancellationToken),
            Failure f => onFailure(f.Errors, cancellationToken),
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Transforms the success value of a <see cref="Result{T}"/> using <paramref name="mapper"/>.
    /// </summary>
    public static Result<TOut> Map<T, TOut>(this Result<T> result, Func<T, TOut> mapper)
    {
        ArgumentNullException.ThrowIfNull(mapper);

        return result.Value switch
        {
            Ok<T> ok => new Ok<TOut>(mapper(ok.Value)),
            Failure f => f,
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Asynchronously transforms the success value of a <see cref="Result{T}"/> using <paramref name="mapper"/>.
    /// </summary>
    public static async ValueTask<Result<TOut>> MapAsync<T, TOut>(
        this Result<T> result,
        Func<T, CancellationToken, ValueTask<TOut>> mapper,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(mapper);

        return result.Value switch
        {
            Ok<T> ok => new Ok<TOut>(await mapper(ok.Value, cancellationToken).ConfigureAwait(false)),
            Failure f => f,
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Chains another operation returning a <see cref="Result{TOut}"/> when <paramref name="result"/> is successful.
    /// </summary>
    public static Result<TOut> Bind<T, TOut>(this Result<T> result, Func<T, Result<TOut>> binder)
    {
        ArgumentNullException.ThrowIfNull(binder);

        return result.Value switch
        {
            Ok<T> ok => binder(ok.Value),
            Failure f => f,
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Chains an operation returning a <see cref="Result"/> when <paramref name="result"/> is successful.
    /// </summary>
    public static Result Bind<T>(this Result<T> result, Func<T, Result> binder)
    {
        ArgumentNullException.ThrowIfNull(binder);

        return result.Value switch
        {
            Ok<T> ok => binder(ok.Value),
            Failure f => f,
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Asynchronously chains another operation returning a <see cref="Result{TOut}"/> when <paramref name="result"/> is successful.
    /// </summary>
    public static ValueTask<Result<TOut>> BindAsync<T, TOut>(
        this Result<T> result,
        Func<T, CancellationToken, ValueTask<Result<TOut>>> binder,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(binder);

        return result.Value switch
        {
            Ok<T> ok => binder(ok.Value, cancellationToken),
            Failure f => ValueTask.FromResult<Result<TOut>>(f),
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Executes a side-effect action if <paramref name="result"/> is successful, then returns <paramref name="result"/> unchanged.
    /// </summary>
    public static Result Tap(this Result result, Action action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (result.Value is Ok)
        {
            action();
        }

        return result;
    }

    /// <summary>
    /// Executes a side-effect action if <paramref name="result"/> is successful, then returns <paramref name="result"/> unchanged.
    /// </summary>
    public static Result<T> Tap<T>(this Result<T> result, Action<T> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        if (result.Value is Ok<T> ok)
        {
            action(ok.Value);
        }

        return result;
    }

    /// <summary>
    /// Validates a condition on a successful <see cref="Result{T}"/>, returning <paramref name="error"/> if the predicate fails.
    /// </summary>
    public static Result<T> Ensure<T>(this Result<T> result, Func<T, bool> predicate, Error error)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentNullException.ThrowIfNull(error);

        if (result.Value is Ok<T> ok && !predicate(ok.Value))
        {
            return error;
        }

        return result;
    }

    /// <summary>
    /// Returns the success value or <paramref name="defaultValue"/> if the result is a failure.
    /// </summary>
    public static T? ValueOrDefault<T>(this Result<T> result, T? defaultValue = default)
        => result.Value is Ok<T> ok ? ok.Value : defaultValue;

    /// <summary>
    /// Returns the success value or throws an <see cref="InvalidOperationException"/> if the result is a failure.
    /// </summary>
    public static T ValueOrThrow<T>(this Result<T> result)
    {
        return result.Value switch
        {
            Ok<T> ok => ok.Value,
            Failure f => throw new InvalidOperationException(
                $"Cannot access value of a failed Result<{typeof(T).Name}>: {f.PrimaryError.Code} - {f.PrimaryError.Message}"),
            _ => throw new InvalidOperationException("Unrecognized Result<T> union state."),
        };
    }

    /// <summary>
    /// Combines multiple <see cref="Result"/> instances into one, aggregating all errors if any failed.
    /// </summary>
    public static Result Combine(params ReadOnlySpan<Result> results)
    {
        List<Error>? errors = null;
        foreach (Result result in results)
        {
            if (result.Value is Failure f)
            {
                errors ??= [];
                errors.AddRange(f.Errors);
            }
        }

        return errors is null ? Result.Success() : Result.Fail(errors);
    }
}
