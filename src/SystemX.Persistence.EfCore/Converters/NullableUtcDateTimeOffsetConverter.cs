using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace SystemX.Persistence.EfCore.Converters;

/// <summary>
/// EF Core <see cref="ValueConverter{TModel, TProvider}"/> that normalizes nullable <see cref="DateTimeOffset"/> values to UTC.
/// </summary>
public sealed class NullableUtcDateTimeOffsetConverter : ValueConverter<DateTimeOffset?, DateTimeOffset?>
{
    /// <summary>
    /// Initializes a new instance of <see cref="NullableUtcDateTimeOffsetConverter"/>.
    /// </summary>
    public NullableUtcDateTimeOffsetConverter()
        : base(
            v => v.HasValue ? v.Value.ToUniversalTime() : null,
            v => v.HasValue ? v.Value.ToUniversalTime() : null)
    {
    }
}
