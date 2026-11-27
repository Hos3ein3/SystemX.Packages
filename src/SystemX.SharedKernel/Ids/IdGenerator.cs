using System;

namespace SystemX.SharedKernel.Ids;

/// <summary>
/// Convenience static helpers for generating identifiers using the default generators.
/// </summary>
public static class IdGenerator
{
    private static readonly GuidV7IdGenerator DefaultGuidV7 = new();
    private static readonly StringIdGenerator DefaultString = new();
    private static readonly LongIdGenerator DefaultLong = new();

    /// <summary>
    /// Generates a new time-ordered <see cref="Guid"/> (version 7).
    /// </summary>
    public static Guid NewGuid() => DefaultGuidV7.NewId();

    /// <summary>
    /// Generates a new random <see cref="Guid"/> (version 4).
    /// </summary>
    public static Guid NewGuidV4() => GuidV4IdGenerator.Instance.NewId();

    /// <summary>
    /// Generates a new sortable 32-character hexadecimal string identifier (Guid v7).
    /// </summary>
    public static string NewStringId() => DefaultString.NewId();

    /// <summary>
    /// Generates a new 64-bit Snowflake identifier.
    /// </summary>
    public static long NewLongId() => DefaultLong.NewId();
}
