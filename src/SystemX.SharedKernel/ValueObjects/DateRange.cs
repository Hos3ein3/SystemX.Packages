using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.SharedKernel.ValueObjects;

/// <summary>
/// Immutable inclusive date/time range with <see cref="Start"/> &lt;= <see cref="End"/>.
/// </summary>
[Experimental("SX0001")]
public sealed class DateRange : ValueObject
{
    private DateRange(DateTimeOffset start, DateTimeOffset end)
    {
        Start = start;
        End = end;
    }

    /// <summary>Gets the inclusive start timestamp (UTC).</summary>
    public DateTimeOffset Start { get; }

    /// <summary>Gets the inclusive end timestamp (UTC).</summary>
    public DateTimeOffset End { get; }

    /// <summary>Gets the duration of the range.</summary>
    public TimeSpan Duration => End - Start;

    /// <summary>
    /// Creates a validated <see cref="DateRange"/>.
    /// </summary>
    public static Result<DateRange> Create(DateTimeOffset start, DateTimeOffset end)
    {
        DateTimeOffset utcStart = start.ToUniversalTime();
        DateTimeOffset utcEnd = end.ToUniversalTime();
        if (utcEnd < utcStart)
        {
            return Error.Validation("ValueObjects.DateRangeInvalid", "End date cannot be earlier than start date.");
        }

        return new DateRange(utcStart, utcEnd);
    }

    /// <summary>
    /// Creates a <see cref="DateRange"/> from trusted input, throwing <see cref="BaseDomainException"/> if invalid.
    /// </summary>
    public static DateRange From(DateTimeOffset start, DateTimeOffset end)
    {
        Result<DateRange> result = Create(start, end);
        return result.TryGetValue(out DateRange? range)
            ? range
            : throw new BaseDomainException(result.GetErrors()[0].Message, result.GetErrors()[0].Code);
    }

    /// <summary>Returns <see langword="true"/> if <paramref name="timestamp"/> falls within [Start, End].</summary>
    public bool Contains(DateTimeOffset timestamp)
    {
        DateTimeOffset utc = timestamp.ToUniversalTime();
        return utc >= Start && utc <= End;
    }

    /// <summary>Returns <see langword="true"/> if this range overlaps <paramref name="other"/>.</summary>
    public bool Overlaps(DateRange other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return Start <= other.End && other.Start <= End;
    }

    /// <inheritdoc />
    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Start;
        yield return End;
    }

    /// <inheritdoc />
    public override string ToString()
        => string.Create(CultureInfo.InvariantCulture, $"{Start:O}..{End:O}");
}
