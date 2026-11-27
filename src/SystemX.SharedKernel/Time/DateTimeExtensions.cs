using System;

namespace SystemX.SharedKernel.Time;

/// <summary>
/// UTC and day-boundary extension methods for <see cref="DateTime"/> and <see cref="DateTimeOffset"/>.
/// </summary>
public static class DateTimeExtensions
{
    /// <summary>
    /// Ensures the <see cref="DateTime"/> is represented in UTC.
    /// Unspecified values are assumed to be UTC.
    /// </summary>
    /// <param name="value">The date and time value.</param>
    /// <returns>A <see cref="DateTime"/> with <see cref="DateTimeKind.Utc"/>.</returns>
    public static DateTime EnsureUtc(this DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
    };

    /// <summary>
    /// Returns the start of the UTC day (00:00:00.0000000) for the given <see cref="DateTime"/>.
    /// </summary>
    /// <param name="value">The date and time value.</param>
    /// <returns>The start of the day in UTC.</returns>
    public static DateTime StartOfDayUtc(this DateTime value)
    {
        DateTime utc = value.EnsureUtc();
        return new DateTime(utc.Year, utc.Month, utc.Day, 0, 0, 0, DateTimeKind.Utc);
    }

    /// <summary>
    /// Returns the end of the UTC day (23:59:59.9999999) for the given <see cref="DateTime"/>.
    /// </summary>
    /// <param name="value">The date and time value.</param>
    /// <returns>The end of the day in UTC.</returns>
    public static DateTime EndOfDayUtc(this DateTime value)
        => value.StartOfDayUtc().AddDays(1).AddTicks(-1);

    /// <summary>
    /// Returns the start of the UTC day (00:00:00+00:00) for the given <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="value">The date and time offset value.</param>
    /// <returns>The start of the day in UTC.</returns>
    public static DateTimeOffset StartOfDayUtc(this DateTimeOffset value)
    {
        DateTimeOffset utc = value.ToUniversalTime();
        return new DateTimeOffset(utc.Year, utc.Month, utc.Day, 0, 0, 0, TimeSpan.Zero);
    }

    /// <summary>
    /// Returns the end of the UTC day (23:59:59.9999999+00:00) for the given <see cref="DateTimeOffset"/>.
    /// </summary>
    /// <param name="value">The date and time offset value.</param>
    /// <returns>The end of the day in UTC.</returns>
    public static DateTimeOffset EndOfDayUtc(this DateTimeOffset value)
        => value.StartOfDayUtc().AddDays(1).AddTicks(-1);
}
