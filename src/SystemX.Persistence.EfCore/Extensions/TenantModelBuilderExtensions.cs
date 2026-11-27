using System;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Markers;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// ModelBuilder extensions for configuring <see cref="IRowTenant{TTenantId}"/> indexes and combined query filters.
/// </summary>
public static class TenantModelBuilderExtensions
{
    /// <summary>
    /// Configures indexes and combined tenant/soft-delete query filters on all entities implementing <see cref="IRowTenant{TTenantId}"/>.
    /// </summary>
    public static ModelBuilder ApplyTenantQueryFilter(
        this ModelBuilder modelBuilder,
        SystemXDbContext context,
        bool includeSoftDeleteFilter = true)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        ArgumentNullException.ThrowIfNull(context);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            Type clrType = entityType.ClrType;
            bool isTenant = IsRowTenant(clrType);
            bool isSoftDelete = includeSoftDeleteFilter && IsSoftDelete(clrType);

            if (!isTenant && !isSoftDelete)
            {
                continue;
            }

            if (isTenant)
            {
                modelBuilder.Entity(clrType).HasIndex(nameof(IRowTenant.TenantId));
                if (typeof(IHasKey<Guid>).IsAssignableFrom(clrType) ||
                    entityType.FindProperty("Id") is not null)
                {
                    modelBuilder.Entity(clrType).HasIndex(nameof(IRowTenant.TenantId), "Id");
                }
            }

            LambdaExpression filter = BuildCombinedFilter(clrType, context, isTenant, isSoftDelete);
            modelBuilder.Entity(clrType).HasQueryFilter(filter);
        }

        return modelBuilder;
    }

    internal static LambdaExpression BuildCombinedFilter(
        Type clrType,
        SystemXDbContext context,
        bool applyTenant,
        bool applySoftDelete)
    {
        ParameterExpression param = Expression.Parameter(clrType, "e");
        Expression? body = null;

        if (applyTenant)
        {
            Expression tenantProp = Expression.Property(param, nameof(IRowTenant.TenantId));
            Expression contextExpr = Expression.Constant(context);
            Expression currentTenantId = Expression.Property(contextExpr, nameof(SystemXDbContext.CurrentTenantId));

            Expression tenantMatch;
            if (tenantProp.Type == typeof(string))
            {
                tenantMatch = Expression.Equal(tenantProp, currentTenantId);
            }
            else
            {
                tenantMatch = Expression.Equal(
                    Expression.Convert(tenantProp, typeof(object)),
                    Expression.Convert(currentTenantId, typeof(object)));
            }

            Expression hasTenantBypass = Expression.Property(contextExpr, nameof(SystemXDbContext.IsTenantFilterBypassed));
            body = Expression.OrElse(hasTenantBypass, tenantMatch);
        }

        if (applySoftDelete)
        {
            Expression isDeletedProp = Expression.Property(param, nameof(ISoftDelete.IsDeleted));
            Expression notDeleted = Expression.Not(isDeletedProp);
            body = body is null ? notDeleted : Expression.AndAlso(body, notDeleted);
        }

        return Expression.Lambda(body!, param);
    }

    internal static bool IsRowTenant(Type type)
        => typeof(IRowTenant).IsAssignableFrom(type) ||
           Array.Exists(type.GetInterfaces(), i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRowTenant<>));

    internal static bool IsSoftDelete(Type type)
        => typeof(ISoftDelete).IsAssignableFrom(type) ||
           Array.Exists(type.GetInterfaces(), i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(ISoftDelete<>));
}
