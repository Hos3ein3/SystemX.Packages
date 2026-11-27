using System;

namespace SystemX.SharedKernel.Time;

/// <summary>
/// Provides an abstraction over system time to enable deterministic testing and avoid direct calls to static clock APIs.
/// </summary>
public interface IClock
{
    /// <summary>
    /// Gets the current UTC date and time as a <see cref="DateTimeOffset"/>.
    /// </summary>
    DateTimeOffset UtcNow { get; }

    /// <summary>
    /// Gets the current UTC date and time as a <see cref="DateTime"/> with <see cref="DateTimeKind.Utc"/>.
    /// </summary>
    DateTime UtcDateTime { get; }

    /// <summary>
    /// Gets the current UTC date as a <see cref="DateOnly"/>.
    /// </summary>
    DateOnly Today { get; }

    /// <summary>
    /// Returns the underlying <see cref="TimeProvider"/> representation of this clock.
    /// </summary>
    /// <returns>A <see cref="TimeProvider"/> backed by this clock.</returns>
    TimeProvider AsTimeProvider();
}
