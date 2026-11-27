using System;
using SystemX.SharedKernel.Time;

namespace SystemX.SharedKernel.Ids;

/// <summary>
/// Generates time-ordered RFC 9562 version 7 <see cref="Guid"/> identifiers using <see cref="IClock"/>.
/// This is the recommended default <see cref="Guid"/> key generator.
/// </summary>
public sealed class GuidV7IdGenerator : IIdGenerator<Guid>
{
    private readonly IClock _clock;

    /// <summary>
    /// Initializes a new instance of <see cref="GuidV7IdGenerator"/>.
    /// </summary>
    /// <param name="clock">The clock used for the v7 timestamp. Defaults to <see cref="SystemClock.Instance"/>.</param>
    public GuidV7IdGenerator(IClock? clock = null)
    {
        _clock = clock ?? SystemClock.Instance;
    }

    /// <inheritdoc />
    public Guid NewId() => Guid.CreateVersion7(_clock.UtcNow);
}
