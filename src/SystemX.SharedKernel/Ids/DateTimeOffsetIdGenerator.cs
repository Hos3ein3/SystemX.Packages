using System;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Ids;

/// <summary>
/// Generates <see cref="DateTimeOffset"/> UTC timestamps.
/// Intended as a timestamp generator, not as a unique entity primary key.
/// </summary>
public sealed class DateTimeOffsetIdGenerator : IIdGenerator<DateTimeOffset>
{
    private readonly IClock _clock;

    /// <summary>
    /// Initializes a new instance of <see cref="DateTimeOffsetIdGenerator"/>.
    /// </summary>
    /// <param name="clock">The clock used to read UTC timestamps. Defaults to <see cref="SystemClock.Instance"/>.</param>
    public DateTimeOffsetIdGenerator(IClock? clock = null)
    {
        _clock = clock ?? SystemClock.Instance;
    }

    /// <inheritdoc />
    public DateTimeOffset NewId() => _clock.UtcNow;
}
