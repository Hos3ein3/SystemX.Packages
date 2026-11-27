using System;
using System.Threading;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Ids;

/// <summary>
/// Thread-safe 64-bit Snowflake-style identifier generator (41-bit timestamp, 10-bit node ID, 12-bit sequence).
/// </summary>
public sealed class LongIdGenerator : IIdGenerator<long>
{
    private const int NodeIdBits = 10;
    private const int SequenceBits = 12;
    private const int MaxNodeId = (1 << NodeIdBits) - 1;
    private const long SequenceMask = (1L << SequenceBits) - 1;
    private const int NodeIdShift = SequenceBits;
    private const int TimestampShift = SequenceBits + NodeIdBits;

    private static readonly DateTimeOffset DefaultEpoch = new(2025, 1, 1, 0, 0, 0, TimeSpan.Zero);

    private readonly IClock _clock;
    private readonly long _epochMs;
    private readonly long _nodeId;
    private readonly Lock _lock = new();

    private long _lastTimestamp = -1L;
    private long _sequence;

    /// <summary>
    /// Initializes a new instance of <see cref="LongIdGenerator"/>.
    /// </summary>
    /// <param name="nodeId">Node identifier in [0, 1023].</param>
    /// <param name="epoch">Custom UTC epoch. Defaults to 2025-01-01T00:00:00Z.</param>
    /// <param name="clock">Clock abstraction. Defaults to <see cref="SystemClock.Instance"/>.</param>
    public LongIdGenerator(int nodeId = 0, DateTimeOffset? epoch = null, IClock? clock = null)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(nodeId);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(nodeId, MaxNodeId);

        _nodeId = nodeId;
        _epochMs = (epoch ?? DefaultEpoch).ToUnixTimeMilliseconds();
        _clock = clock ?? SystemClock.Instance;
    }

    /// <inheritdoc />
    public long NewId()
    {
        lock (_lock)
        {
            long timestamp = _clock.UtcNow.ToUnixTimeMilliseconds();
            if (timestamp < _lastTimestamp)
            {
                timestamp = _lastTimestamp;
            }

            if (timestamp == _lastTimestamp)
            {
                _sequence = (_sequence + 1) & SequenceMask;
                if (_sequence == 0)
                {
                    // Sequence exhausted within the same millisecond; advance logical timestamp by 1 ms.
                    timestamp = _lastTimestamp + 1;
                }
            }
            else
            {
                _sequence = 0;
            }

            _lastTimestamp = timestamp;
            long elapsed = Math.Max(0L, timestamp - _epochMs);
            return (elapsed << TimestampShift) | (_nodeId << NodeIdShift) | _sequence;
        }
    }
}
