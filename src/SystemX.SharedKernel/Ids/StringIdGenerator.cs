using System;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Ids;

/// <summary>
/// Generates sortable 32-character hexadecimal string identifiers backed by <see cref="Guid.CreateVersion7(DateTimeOffset)"/>.
/// </summary>
public sealed class StringIdGenerator : IIdGenerator<string>
{
    private readonly IClock _clock;

    /// <summary>
    /// Initializes a new instance of <see cref="StringIdGenerator"/>.
    /// </summary>
    /// <param name="clock">The clock used for the v7 timestamp. Defaults to <see cref="SystemClock.Instance"/>.</param>
    public StringIdGenerator(IClock? clock = null)
    {
        _clock = clock ?? SystemClock.Instance;
    }

    /// <inheritdoc />
    public string NewId() => Guid.CreateVersion7(_clock.UtcNow).ToString("N");
}
