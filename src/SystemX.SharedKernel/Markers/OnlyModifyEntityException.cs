using System;
using SystemX.SharedKernel.Domain;

namespace SystemX.SharedKernel.Markers;

/// <summary>
/// Exception thrown by a store when an <see cref="IOnlyModifyEntity"/> is inserted or deleted from application code.
/// </summary>
public sealed class OnlyModifyEntityException : BaseDomainException
{
    /// <summary>
    /// Gets the entity type that violated the modify-only rule.
    /// </summary>
    public Type EntityType { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="OnlyModifyEntityException"/>.
    /// </summary>
    /// <param name="entityType">The entity CLR type.</param>
    /// <param name="operation">The attempted disallowed operation (for example <c>Insert</c> or <c>Delete</c>).</param>
    public OnlyModifyEntityException(Type entityType, string operation = "InsertOrDelete")
        : base(
            $"Entity '{(entityType ?? throw new ArgumentNullException(nameof(entityType))).Name}' is marked with {nameof(IOnlyModifyEntity)} and does not allow '{operation}' from application code.",
            "Markers.OnlyModifyViolation")
    {
        EntityType = entityType;
    }
}
