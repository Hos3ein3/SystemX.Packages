using System;
using SystemX.SharedKernel.Guards;

namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Strongly typed tenant identifier wrapping a non-empty string value (or <see cref="Host"/> / <see cref="Empty"/>).
/// </summary>
public readonly record struct TenantId
{
    /// <summary>
    /// Represents the empty/unset tenant identifier.
    /// </summary>
    public static readonly TenantId Empty = new();

    /// <summary>
    /// Represents the host (shared/no-tenant) identifier.
    /// </summary>
    public static readonly TenantId Host = new("__host__", skipValidation: true);

    private readonly string? _value;

    private TenantId(string value, bool skipValidation)
    {
        _value = skipValidation ? value : Guard.Against.NullOrWhiteSpace(value).Trim();
    }

    /// <summary>
    /// Initializes a new <see cref="TenantId"/> from a non-empty string.
    /// </summary>
    /// <param name="value">The tenant identifier string.</param>
    public TenantId(string value)
        : this(value, skipValidation: false)
    {
    }

    /// <summary>
    /// Gets the underlying string value (empty string for <see cref="Empty"/>).
    /// </summary>
    public string Value => _value ?? string.Empty;

    /// <summary>
    /// Gets a value indicating whether this identifier is empty.
    /// </summary>
    public bool IsEmpty => string.IsNullOrEmpty(_value);

    /// <summary>
    /// Gets a value indicating whether this identifier represents the host context.
    /// </summary>
    public bool IsHost => this == Host;

    /// <summary>
    /// Implicitly converts a <see cref="TenantId"/> to its string <see cref="Value"/>.
    /// </summary>
    public static implicit operator string(TenantId id) => id.Value;

    /// <summary>
    /// Implicitly converts a non-empty string to a <see cref="TenantId"/>.
    /// </summary>
    public static implicit operator TenantId(string value) => new(value);

    /// <inheritdoc />
    public override string ToString() => Value;
}
