using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Guards;

/// <summary>
/// Built-in defensive guard clause extensions on <see cref="IGuardClause"/>.
/// </summary>
public static class GuardClauseExtensions
{
    /// <summary>
    /// Throws <see cref="ArgumentNullException"/> if <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    public static T Null<T>(
        this IGuardClause guardClause,
        [NotNull] T? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(value, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentNullException"/> if <paramref name="value"/> is <see langword="null"/>.
    /// </summary>
    public static T Null<T>(
        this IGuardClause guardClause,
        [NotNull] T? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        if (!value.HasValue)
        {
            ThrowArgumentNull(paramName);
        }

        return value.Value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentNullException"/> or <see cref="ArgumentException"/> if <paramref name="value"/> is null or empty.
    /// </summary>
    public static string NullOrEmpty(
        this IGuardClause guardClause,
        [NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentException.ThrowIfNullOrEmpty(value, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentNullException"/> or <see cref="ArgumentException"/> if <paramref name="value"/> is null, empty, or whitespace.
    /// </summary>
    public static string NullOrWhiteSpace(
        this IGuardClause guardClause,
        [NotNull] string? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentException.ThrowIfNullOrWhiteSpace(value, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentNullException"/> or <see cref="ArgumentException"/> if <paramref name="value"/> is null or contains no elements.
    /// </summary>
    public static IEnumerable<T> NullOrEmpty<T>(
        this IGuardClause guardClause,
        [NotNull] IEnumerable<T>? value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(value, paramName);

        if (value is IReadOnlyCollection<T> readOnlyCollection)
        {
            if (readOnlyCollection.Count == 0)
            {
                ThrowEmptyCollection(paramName);
            }

            return value;
        }

        if (value is ICollection<T> collection)
        {
            if (collection.Count == 0)
            {
                ThrowEmptyCollection(paramName);
            }

            return value;
        }

        T[] materialized = value.ToArray();
        if (materialized.Length == 0)
        {
            ThrowEmptyCollection(paramName);
        }

        return materialized;
    }

    /// <summary>
    /// Throws <see cref="ArgumentException"/> if <paramref name="value"/> equals <c>default(T)</c>.
    /// </summary>
    public static T Default<T>(
        this IGuardClause guardClause,
        T value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        if (EqualityComparer<T>.Default.Equals(value, default!))
        {
            ThrowArgument("Value cannot be the default value.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentException"/> if <paramref name="value"/> is <see cref="Guid.Empty"/>.
    /// </summary>
    public static Guid EmptyGuid(
        this IGuardClause guardClause,
        Guid value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        if (value == Guid.Empty)
        {
            ThrowArgument("Guid cannot be empty.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is outside [<paramref name="min"/>, <paramref name="max"/>].
    /// </summary>
    public static T OutOfRange<T>(
        this IGuardClause guardClause,
        T value,
        T min,
        T max,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        if (value.CompareTo(min) < 0 || value.CompareTo(max) > 0)
        {
            ThrowOutOfRange(value, $"Value must be between {min} and {max}.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative.
    /// </summary>
    public static T Negative<T>(
        this IGuardClause guardClause,
        T value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : INumberBase<T>
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentOutOfRangeException.ThrowIfNegative(value, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is negative or zero.
    /// </summary>
    public static T NegativeOrZero<T>(
        this IGuardClause guardClause,
        T value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : INumberBase<T>
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(value, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is zero.
    /// </summary>
    public static T Zero<T>(
        this IGuardClause guardClause,
        T value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : INumberBase<T>
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentOutOfRangeException.ThrowIfZero(value, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is greater than <paramref name="max"/>.
    /// </summary>
    public static T GreaterThan<T>(
        this IGuardClause guardClause,
        T value,
        T max,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(value, max, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is less than <paramref name="min"/>.
    /// </summary>
    public static T LessThan<T>(
        this IGuardClause guardClause,
        T value,
        T min,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentOutOfRangeException.ThrowIfLessThan(value, min, paramName);
        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentException"/> if <paramref name="value"/> is null or shorter than <paramref name="minLength"/>.
    /// </summary>
    public static string MinLength(
        this IGuardClause guardClause,
        [NotNull] string? value,
        int minLength,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(value, paramName);
        if (value.Length < minLength)
        {
            ThrowArgument($"Length must be at least {minLength} characters.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentException"/> if <paramref name="value"/> is null or longer than <paramref name="maxLength"/>.
    /// </summary>
    public static string MaxLength(
        this IGuardClause guardClause,
        [NotNull] string? value,
        int maxLength,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(value, paramName);
        if (value.Length > maxLength)
        {
            ThrowArgument($"Length must be at most {maxLength} characters.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentException"/> if <paramref name="value"/> does not match <paramref name="pattern"/>.
    /// </summary>
    public static string InvalidFormat(
        this IGuardClause guardClause,
        [NotNull] string? value,
        Regex pattern,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(value, paramName);
        ArgumentNullException.ThrowIfNull(pattern);

        if (!pattern.IsMatch(value))
        {
            ThrowArgument("Value does not match the required format.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentException"/> if <paramref name="predicate"/> returns <see langword="false"/> for <paramref name="value"/>.
    /// </summary>
    public static T InvalidInput<T>(
        this IGuardClause guardClause,
        T value,
        Func<T, bool> predicate,
        string message,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);

        if (!predicate(value))
        {
            ThrowArgument(message, paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is not a defined member of <typeparamref name="TEnum"/>.
    /// </summary>
    public static TEnum EnumOutOfRange<TEnum>(
        this IGuardClause guardClause,
        TEnum value,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where TEnum : struct, Enum
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        if (!Enum.IsDefined(value))
        {
            ThrowOutOfRange(value, $"Value '{value}' is not defined for enum {typeof(TEnum).Name}.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the past relative to <paramref name="clock"/>.
    /// </summary>
    public static DateTimeOffset PastDate(
        this IGuardClause guardClause,
        DateTimeOffset value,
        IClock clock,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(clock);

        if (value < clock.UtcNow)
        {
            ThrowOutOfRange(value, "Date cannot be in the past.", paramName);
        }

        return value;
    }

    /// <summary>
    /// Throws <see cref="ArgumentOutOfRangeException"/> if <paramref name="value"/> is in the future relative to <paramref name="clock"/>.
    /// </summary>
    public static DateTimeOffset FutureDate(
        this IGuardClause guardClause,
        DateTimeOffset value,
        IClock clock,
        [CallerArgumentExpression(nameof(value))] string? paramName = null)
    {
        ArgumentNullException.ThrowIfNull(guardClause);
        ArgumentNullException.ThrowIfNull(clock);

        if (value > clock.UtcNow)
        {
            ThrowOutOfRange(value, "Date cannot be in the future.", paramName);
        }

        return value;
    }

    [DoesNotReturn]
    private static void ThrowArgumentNull(string? paramName) =>
        throw new ArgumentNullException(paramName);

    [DoesNotReturn]
    private static void ThrowEmptyCollection(string? paramName) =>
        throw new ArgumentException("Collection cannot be empty.", paramName);

    [DoesNotReturn]
    private static void ThrowArgument(string message, string? paramName) =>
        throw new ArgumentException(message, paramName);

    [DoesNotReturn]
    private static void ThrowOutOfRange<T>(T value, string message, string? paramName) =>
        throw new ArgumentOutOfRangeException(paramName, value, message);
}
