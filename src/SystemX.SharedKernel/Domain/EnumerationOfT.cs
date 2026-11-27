using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Smart enumeration base class with a strongly typed identifier, name, optional display/description,
/// thread-safe cached discovery, and value-based equality and comparison.
/// </summary>
/// <typeparam name="TSelf">The concrete enumeration type.</typeparam>
/// <typeparam name="TId">The identifier type.</typeparam>
public abstract class Enumeration<TSelf, TId> : IEquatable<Enumeration<TSelf, TId>>, IComparable<Enumeration<TSelf, TId>>
    where TSelf : Enumeration<TSelf, TId>
    where TId : notnull, IEquatable<TId>, IComparable<TId>
{
    private static readonly Lazy<IReadOnlyList<TSelf>> CachedValues = new(DiscoverValues, isThreadSafe: true);

    /// <summary>
    /// Initializes a new enumeration member.
    /// </summary>
    /// <param name="id">The unique identifier.</param>
    /// <param name="name">The canonical name.</param>
    /// <param name="display">Optional human-friendly display label.</param>
    /// <param name="description">Optional longer description.</param>
    protected Enumeration(TId id, string name, string? display = null, string? description = null)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);

        Id = id;
        Name = name;
        Display = display;
        Description = description;
    }

    /// <summary>
    /// Gets the unique identifier of this enumeration member.
    /// </summary>
    public TId Id { get; }

    /// <summary>
    /// Gets the canonical name of this enumeration member.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Gets the optional display label of this enumeration member.
    /// </summary>
    public string? Display { get; }

    /// <summary>
    /// Gets the optional description of this enumeration member.
    /// </summary>
    public string? Description { get; }

    /// <summary>
    /// Returns all declared members of <typeparamref name="TSelf"/> (cached and thread-safe).
    /// </summary>
    public static IReadOnlyList<TSelf> GetAll() => CachedValues.Value;

    /// <summary>
    /// Finds the member with the specified <paramref name="id"/>, or throws <see cref="BaseDomainException"/> if unknown.
    /// </summary>
    public static TSelf FromId(TId id)
    {
        if (TryFromId(id, out TSelf? match))
        {
            return match;
        }

        throw new BaseDomainException(
            $"'{id}' is not a valid id for {typeof(TSelf).Name}.",
            "Domain.EnumerationInvalidId");
    }

    /// <summary>
    /// Attempts to find the member with the specified <paramref name="id"/>.
    /// </summary>
    public static bool TryFromId(TId id, [MaybeNullWhen(false)] out TSelf value)
    {
        foreach (TSelf item in GetAll())
        {
            if (EqualityComparer<TId>.Default.Equals(item.Id, id))
            {
                value = item;
                return true;
            }
        }

        value = null;
        return false;
    }

    /// <summary>
    /// Finds the member with the specified <paramref name="name"/>, or throws <see cref="BaseDomainException"/> if unknown.
    /// </summary>
    public static TSelf FromName(string name, bool ignoreCase = false)
    {
        if (TryFromName(name, ignoreCase, out TSelf? match))
        {
            return match;
        }

        throw new BaseDomainException(
            $"'{name}' is not a valid name for {typeof(TSelf).Name}.",
            "Domain.EnumerationInvalidName");
    }

    /// <summary>
    /// Attempts to find the member with the specified <paramref name="name"/>.
    /// </summary>
    public static bool TryFromName(string? name, [MaybeNullWhen(false)] out TSelf value)
        => TryFromName(name, ignoreCase: false, out value);

    /// <summary>
    /// Attempts to find the member with the specified <paramref name="name"/>.
    /// </summary>
    public static bool TryFromName(string? name, bool ignoreCase, [MaybeNullWhen(false)] out TSelf value)
    {
        if (!string.IsNullOrWhiteSpace(name))
        {
            StringComparison comparison = ignoreCase ? StringComparison.OrdinalIgnoreCase : StringComparison.Ordinal;
            foreach (TSelf item in GetAll())
            {
                if (string.Equals(item.Name, name, comparison))
                {
                    value = item;
                    return true;
                }
            }
        }

        value = null;
        return false;
    }

    /// <inheritdoc />
    public bool Equals(Enumeration<TSelf, TId>? other)
    {
        if (other is null)
        {
            return false;
        }

        return GetType() == other.GetType() && EqualityComparer<TId>.Default.Equals(Id, other.Id);
    }

    /// <inheritdoc />
    public override bool Equals(object? obj) => obj is Enumeration<TSelf, TId> other && Equals(other);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(GetType(), Id);

    /// <inheritdoc />
    public int CompareTo(Enumeration<TSelf, TId>? other)
        => other is null ? 1 : Comparer<TId>.Default.Compare(Id, other.Id);

    /// <inheritdoc />
    public override string ToString() => Name;

    /// <summary>
    /// Equality operator.
    /// </summary>
    public static bool operator ==(Enumeration<TSelf, TId>? left, Enumeration<TSelf, TId>? right)
        => left is null ? right is null : left.Equals(right);

    /// <summary>
    /// Inequality operator.
    /// </summary>
    public static bool operator !=(Enumeration<TSelf, TId>? left, Enumeration<TSelf, TId>? right) => !(left == right);

    /// <summary>
    /// Less-than operator.
    /// </summary>
    public static bool operator <(Enumeration<TSelf, TId>? left, Enumeration<TSelf, TId>? right)
        => left is null ? right is not null : left.CompareTo(right) < 0;

    /// <summary>
    /// Less-than-or-equal operator.
    /// </summary>
    public static bool operator <=(Enumeration<TSelf, TId>? left, Enumeration<TSelf, TId>? right)
        => left is null || left.CompareTo(right) <= 0;

    /// <summary>
    /// Greater-than operator.
    /// </summary>
    public static bool operator >(Enumeration<TSelf, TId>? left, Enumeration<TSelf, TId>? right)
        => left is not null && left.CompareTo(right) > 0;

    /// <summary>
    /// Greater-than-or-equal operator.
    /// </summary>
    public static bool operator >=(Enumeration<TSelf, TId>? left, Enumeration<TSelf, TId>? right)
        => left is null ? right is null : left.CompareTo(right) >= 0;

    private static IReadOnlyList<TSelf> DiscoverValues()
    {
        FieldInfo[] fields = typeof(TSelf).GetFields(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        return fields
            .Where(f => f.IsInitOnly && typeof(TSelf).IsAssignableFrom(f.FieldType))
            .Select(f => f.GetValue(null))
            .OfType<TSelf>()
            .OrderBy(e => e.Id)
            .ToArray();
    }
}
