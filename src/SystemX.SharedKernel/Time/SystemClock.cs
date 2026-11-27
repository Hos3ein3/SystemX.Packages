using System;

namespace SystemX.SharedKernel.Time;

/// <summary>
/// Default <see cref="IClock"/> implementation backed by a <see cref="TimeProvider"/>.
/// </summary>
public sealed class SystemClock : IClock
{
    /// <summary>
    /// Shared singleton instance using <see cref="TimeProvider.System"/>.
    /// </summary>
    public static readonly SystemClock Instance = new();

    private readonly TimeProvider _provider;

    /// <summary>
    /// Initializes a new instance of <see cref="SystemClock"/>.
    /// </summary>
    /// <param name="provider">The <see cref="TimeProvider"/> to wrap. Defaults to <see cref="TimeProvider.System"/> when <see langword="null"/>.</param>
    public SystemClock(TimeProvider? provider = null)
    {
        _provider = provider ?? TimeProvider.System;
    }

    /// <inheritdoc />
    public DateTimeOffset UtcNow => _provider.GetUtcNow();

    /// <inheritdoc />
    public DateTime UtcDateTime => _provider.GetUtcNow().UtcDateTime;

    /// <inheritdoc />
    public DateOnly Today => DateOnly.FromDateTime(_provider.GetUtcNow().UtcDateTime);

    /// <inheritdoc />
    public TimeProvider AsTimeProvider() => _provider;
}
