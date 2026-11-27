using System;
using System.Collections.Generic;
using System.Linq;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Detects incompatible combinations of entity marker interfaces on a given CLR <see cref="Type"/>.
/// </summary>
public static class MarkerConflicts
{
    private static readonly Type[] OnlyInsertIncompatible =
    [
        typeof(IModifyAudit<>),
        typeof(ISoftDelete<>),
        typeof(IArchivable<>),
        typeof(IConcurrency),
        typeof(IRowVersion),
        typeof(IVersioned),
        typeof(IOnlyModifyEntity),
    ];

    private static readonly Type[] OnlyModifyIncompatible =
    [
        typeof(ISoftDelete<>),
        typeof(IOnlyInsertEntity),
    ];

    /// <summary>
    /// Inspects <paramref name="entityType"/> and returns all conflicting marker interface pairs.
    /// </summary>
    /// <param name="entityType">The entity CLR type to inspect.</param>
    /// <returns>A read-only list of conflicting marker pairs.</returns>
    public static IReadOnlyList<(Type First, Type Second)> FindConflicts(Type entityType)
    {
        ArgumentNullException.ThrowIfNull(entityType);

        Type[] interfaces = entityType.GetInterfaces();
        List<(Type First, Type Second)> conflicts = [];

        bool hasOnlyInsert = HasMarker(interfaces, typeof(IOnlyInsertEntity));
        bool hasOnlyModify = HasMarker(interfaces, typeof(IOnlyModifyEntity));

        if (hasOnlyInsert)
        {
            foreach (Type incompatible in OnlyInsertIncompatible)
            {
                if (HasMarker(interfaces, incompatible))
                {
                    conflicts.Add((typeof(IOnlyInsertEntity), incompatible));
                }
            }
        }

        if (hasOnlyModify)
        {
            foreach (Type incompatible in OnlyModifyIncompatible)
            {
                // Avoid duplicating (IOnlyInsertEntity, IOnlyModifyEntity) if both are present
                if (incompatible == typeof(IOnlyInsertEntity) && hasOnlyInsert)
                {
                    continue;
                }

                if (HasMarker(interfaces, incompatible))
                {
                    conflicts.Add((typeof(IOnlyModifyEntity), incompatible));
                }
            }
        }

        if (HasMarker(interfaces, typeof(IRowVersion)) && HasMarker(interfaces, typeof(IConcurrency)))
        {
            conflicts.Add((typeof(IRowVersion), typeof(IConcurrency)));
        }

        return conflicts;
    }

    private static bool HasMarker(Type[] interfaces, Type marker)
    {
        if (!marker.IsGenericTypeDefinition)
        {
            return interfaces.Contains(marker);
        }

        return interfaces.Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == marker);
    }
}
