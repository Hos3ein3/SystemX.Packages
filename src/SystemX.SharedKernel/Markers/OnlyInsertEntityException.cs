using System;
using SystemX.SharedKernel.Domain;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Exception thrown by a store when an <see cref="IOnlyInsertEntity"/> is updated or deleted.
/// </summary>
public sealed class OnlyInsertEntityException : BaseDomainException
{
    /// <summary>
    /// Gets the entity type that violated the insert-only rule.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="OnlyInsertEntityException"/>.
    /// </summary>
    /// <param name="entityType">The entity CLR type.</param>
    /// <param name="operation">The attempted disallowed operation (for example <c>Update</c> or <c>Delete</c>).</param>
    public OnlyInsertEntityException(Type entityType, string operation = "Modify")
        : base(
            $"Entity '{(entityType ?? throw new ArgumentNullException(nameof(entityType))).Name}' is marked with {nameof(IOnlyInsertEntity)} and cannot be {operation}.",
            "Markers.OnlyInsertViolation")
    {
        EntityType = entityType;
    }
}
