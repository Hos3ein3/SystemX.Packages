using System;

namespace SystemX.SharedKernel.Ids;

/// <summary>
/// Generates random RFC 4122 version 4 <see cref="Guid"/> identifiers.
/// </summary>
public sealed class GuidV4IdGenerator : IIdGenerator<Guid>
{
    /// <summary>
    /// Shared singleton instance.
    /// </summary>
    public static readonly GuidV4IdGenerator Instance = new();

    /// <inheritdoc />
    public Guid NewId() => Guid.NewGuid();
}
