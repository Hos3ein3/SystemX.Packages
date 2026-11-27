using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SystemX.SharedKernel.Domain;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// ModelBuilder extensions for configuring primary key value generation based on key CLR type.
/// </summary>
public static class KeyModelBuilderExtensions
{
    /// <summary>
    /// Configures <c>ValueGeneratedNever</c> for client-generated keys (<see cref="Guid"/>, <see cref="string"/>, <see cref="long"/>)
    /// and <c>ValueGeneratedOnAdd</c> for database-generated <see cref="int"/> keys.
    /// </summary>
    public static ModelBuilder ConfigureKeys(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            IMutableKey? pk = entityType.FindPrimaryKey();
            if (pk is null || pk.Properties.Count != 1)
            {
                continue;
            }

            IMutableProperty keyProp = pk.Properties[0];
            if (keyProp.ClrType == typeof(int))
            {
                keyProp.ValueGenerated = ValueGenerated.OnAdd;
            }
            else if (keyProp.ClrType == typeof(Guid) ||
                     keyProp.ClrType == typeof(long) ||
                     keyProp.ClrType == typeof(string) ||
                     typeof(IStronglyTypedId<Guid>).IsAssignableFrom(keyProp.ClrType) ||
                     typeof(IStronglyTypedId<string>).IsAssignableFrom(keyProp.ClrType) ||
                     typeof(IStronglyTypedId<long>).IsAssignableFrom(keyProp.ClrType))
            {
                keyProp.ValueGenerated = ValueGenerated.Never;
            }
        }

        return modelBuilder;
    }
}
