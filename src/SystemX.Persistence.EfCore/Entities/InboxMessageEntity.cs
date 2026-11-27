using System;
using SystemX.SharedKernel.Messaging;

namespace SystemX.Persistence.EfCore.Entities;

/// <summary>
/// EF Core persistence entity for <see cref="IInboxMessage"/>.
/// </summary>
public sealed class InboxMessageEntity : IInboxMessage
{
    /// <inheritdoc />
    public Guid Id { get; set; }

    /// <inheritdoc />
    public Guid MessageId { get; set; }

    /// <inheritdoc />
    public string Type { get; set; } = string.Empty;

    /// <inheritdoc />
    public string Payload { get; set; } = string.Empty;

    /// <inheritdoc />
    public string Handler { get; set; } = string.Empty;

    /// <inheritdoc />
    public DateTimeOffset ReceivedOnUtc { get; set; }

    /// <inheritdoc />
    public DateTimeOffset? ProcessedOnUtc { get; set; }

    /// <inheritdoc />
    public string? Error { get; set; }
}
