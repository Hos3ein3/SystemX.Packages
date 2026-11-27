using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// ModelBuilder extensions for storing enum properties as strings.
/// </summary>
public static class EnumModelBuilderExtensions
{
    /// <summary>
    /// Configures all enum properties in the model to be stored as strings with max length 64.
    /// </summary>
    public static ModelBuilder ConfigureEnumsAsStrings(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (IMutableProperty prop in entityType.GetProperties())
            {
                Type underlying = Nullable.GetUnderlyingType(prop.ClrType) ?? prop.ClrType;
                if (underlying.IsEnum && prop.GetProviderClrType() is null)
                {
                    prop.SetProviderClrType(typeof(string));
                    if (prop.GetMaxLength() is null)
                    {
                        prop.SetMaxLength(64);
                    }
                }
            }
        }

        return modelBuilder;
    }
}
