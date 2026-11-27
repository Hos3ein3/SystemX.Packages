using System;
using SystemX.SharedKernel.Idempotency;

namespace SystemX.Persistence.EfCore.Entities;

/// <summary>
/// EF Core persistence entity for <see cref="IIdempotencyRecord"/>.
/// </summary>
public sealed class IdempotencyRecordEntity : IIdempotencyRecord
{
    /// <inheritdoc />
    public string Key { get; set; } = string.Empty;

    /// <inheritdoc />
    public string RequestName { get; set; } = string.Empty;

    /// <inheritdoc />
    public string RequestHash { get; set; } = string.Empty;

    /// <inheritdoc />
    public IdempotencyStatus Status { get; set; }

    /// <inheritdoc />
    public string? ResponsePayload { get; set; }

    /// <inheritdoc />
    public DateTimeOffset CreatedOnUtc { get; set; }

    /// <inheritdoc />
    public DateTimeOffset ExpiresOnUtc { get; set; }
}
