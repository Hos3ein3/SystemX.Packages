using System;
using System.Threading;

namespace SystemX.SharedKernel.Time;

/// <summary>
/// Deterministic <see cref="IClock"/> implementation for unit tests.
/// </summary>
public sealed class FixedClock : IClock
{
    private DateTimeOffset _utcNow;
    private readonly Lock _lock = new();

    /// <summary>
    /// Initializes a new instance of <see cref="FixedClock"/> at the specified UTC time.
    /// </summary>
    /// <param name="initialUtcNow">The initial UTC timestamp. Defaults to 2026-01-01T00:00:00Z if not specified.</param>
    public FixedClock(DateTimeOffset? initialUtcNow = null)
    {
        _utcNow = initialUtcNow?.ToUniversalTime() ?? new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
    }

    /// <inheritdoc />
    public DateTimeOffset UtcNow
    {
        get
        {
            lock (_lock)
            {
                return _utcNow;
            }
        }
    }

    /// <inheritdoc />
    public DateTime UtcDateTime => UtcNow.UtcDateTime;

    /// <inheritdoc />
    public DateOnly Today => DateOnly.FromDateTime(UtcDateTime);

    /// <summary>
    /// Sets the clock to a specific UTC timestamp.
    /// </summary>
    /// <param name="utcNow">The new UTC timestamp.</param>
    public void Set(DateTimeOffset utcNow)
    {
        lock (_lock)
        {
            _utcNow = utcNow.ToUniversalTime();
        }
    }

    /// <summary>
    /// Advances the clock by the specified duration.
    /// </summary>
    /// <param name="duration">The time span to add.</param>
    public void Advance(TimeSpan duration)
    {
        lock (_lock)
        {
            _utcNow = _utcNow.Add(duration);
        }
    }

    /// <inheritdoc />
    public TimeProvider AsTimeProvider() => new FixedTimeProvider(this);

    private sealed class FixedTimeProvider(FixedClock clock) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => clock.UtcNow;
    }
}
