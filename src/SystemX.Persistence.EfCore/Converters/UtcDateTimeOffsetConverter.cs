using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SystemX.Persistence.EfCore.Converters;

/// <summary>
/// EF Core <see cref="ValueConverter{TModel, TProvider}"/> that normalizes <see cref="DateTimeOffset"/> values to UTC.
/// </summary>
public sealed class UtcDateTimeOffsetConverter : ValueConverter<DateTimeOffset, DateTimeOffset>
{
    /// <summary>
    /// Initializes a new instance of <see cref="UtcDateTimeOffsetConverter"/>.
    /// </summary>
    public UtcDateTimeOffsetConverter()
        : base(
            v => v.ToUniversalTime(),
            v => v.ToUniversalTime())
    {
    }
}
