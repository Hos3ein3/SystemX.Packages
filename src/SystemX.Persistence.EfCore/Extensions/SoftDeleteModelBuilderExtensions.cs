using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemX.SharedKernel.Markers;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// ModelBuilder extensions for configuring <see cref="ISoftDelete{TUserId}"/> query filters and indexes.
/// </summary>
public static class SoftDeleteModelBuilderExtensions
{
    /// <summary>
    /// Applies soft-delete indexes and query filters to entities implementing <see cref="ISoftDelete{TUserId}"/>.
    /// </summary>
    public static ModelBuilder ApplySoftDeleteQueryFilter(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            Type clrType = entityType.ClrType;
            if (!TenantModelBuilderExtensions.IsSoftDelete(clrType))
            {
                continue;
            }

            modelBuilder.Entity(clrType).HasIndex(nameof(ISoftDelete.IsDeleted));

            ParameterExpression param = Expression.Parameter(clrType, "e");
            Expression notDeleted = Expression.Not(Expression.Property(param, nameof(ISoftDelete.IsDeleted)));
            modelBuilder.Entity(clrType).HasQueryFilter(Expression.Lambda(notDeleted, param));
        }

        return modelBuilder;
    }

    /// <summary>
    /// Adds an index with an optional provider-specific SQL filter predicate (for example <c>"IsDeleted = 0"</c>).
    /// </summary>
    public static IndexBuilder<TEntity> HasSoftDeleteUniqueIndex<TEntity>(
        this EntityTypeBuilder<TEntity> builder,
        Expression<Func<TEntity, object?>> indexExpression,
        string? providerSqlFilter = null)
        where TEntity : class
    {
        ArgumentNullException.ThrowIfNull(builder);
        ArgumentNullException.ThrowIfNull(indexExpression);

        IndexBuilder<TEntity> index = builder.HasIndex(indexExpression).IsUnique();
        if (!string.IsNullOrWhiteSpace(providerSqlFilter))
        {
            index.HasFilter(providerSqlFilter);
        }

        return index;
    }
}
