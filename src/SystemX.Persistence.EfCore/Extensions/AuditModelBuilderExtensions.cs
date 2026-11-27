using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using SystemX.SharedKernel.Markers;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// ModelBuilder extensions for configuring audit and soft-delete column lengths and names.
/// </summary>
public static class AuditModelBuilderExtensions
{
    /// <summary>Default maximum length for user identifier audit columns.</summary>
    public const int DefaultUserIdMaxLength = 256;

    /// <summary>
    /// Configures column lengths for <see cref="ICreateAudit{TUserId}"/>, <see cref="IModifyAudit{TUserId}"/>,
    /// and <see cref="ISoftDelete{TUserId}"/> properties.
    /// </summary>
    public static ModelBuilder ConfigureAuditColumns(this ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);

        foreach (IMutableEntityType entityType in modelBuilder.Model.GetEntityTypes())
        {
            Type clrType = entityType.ClrType;

            if (HasMarker(clrType, typeof(ICreateAudit<>)))
            {
                ConfigureStringLengthIfPresent(entityType, nameof(ICreateAudit.CreatedBy));
            }

            if (HasMarker(clrType, typeof(IModifyAudit<>)))
            {
                ConfigureStringLengthIfPresent(entityType, nameof(IModifyAudit.ModifiedBy));
            }

            if (HasMarker(clrType, typeof(ISoftDelete<>)))
            {
                ConfigureStringLengthIfPresent(entityType, nameof(ISoftDelete.DeletedBy));
            }
        }

        return modelBuilder;
    }

    private static void ConfigureStringLengthIfPresent(IMutableEntityType entityType, string propertyName)
    {
        IMutableProperty? prop = entityType.FindProperty(propertyName);
        if (prop is not null && prop.ClrType == typeof(string) && prop.GetMaxLength() is null)
        {
            prop.SetMaxLength(DefaultUserIdMaxLength);
        }
    }

    private static bool HasMarker(Type type, Type openGeneric)
        => Array.Exists(type.GetInterfaces(), i => i.IsGenericType && i.GetGenericTypeDefinition() == openGeneric);
}
