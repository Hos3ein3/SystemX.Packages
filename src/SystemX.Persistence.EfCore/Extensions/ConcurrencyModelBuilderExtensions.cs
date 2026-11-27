using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SystemX.SharedKernel.Markers;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// ModelBuilder extensions for configuring <see cref="IRowVersion"/> and <see cref="IConcurrency"/> markers.
/// </summary>
public static class ConcurrencyModelBuilderExtensions
{
    /// <summary>
    /// Configures <see cref="IRowVersion.RowVersion"/> as a database-generated rowversion
    /// and <see cref="IConcurrency.ConcurrencyToken"/> as an optimistic concurrency token (max length 64).
    /// </summary>
    public static ModelBuilder ConfigureConcurrency(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            Type clrType = entityType.ClrType;

            if (typeof(IRowVersion).IsAssignableFrom(clrType))
            {
                modelBuilder.Entity(clrType)
                    .Property(nameof(IRowVersion.RowVersion))
                    .IsRowVersion();
            }

            if (typeof(IConcurrency).IsAssignableFrom(clrType))
            {
                modelBuilder.Entity(clrType)
                    .Property(nameof(IConcurrency.ConcurrencyToken))
                    .IsConcurrencyToken()
                    .HasMaxLength(64);
            }
        }

        return modelBuilder;
    }
}
