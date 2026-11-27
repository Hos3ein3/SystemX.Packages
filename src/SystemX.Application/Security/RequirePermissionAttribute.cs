using System;

namespace SystemX.Application.Security;

/// <summary>
/// Specifies a permission required by the current user to execute a command or query.
/// Enforced by the authorization decorator.
/// </summary>
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true, Inherited = true)]
public sealed class RequirePermissionAttribute : Attribute
{
    /// <summary>
    /// Initializes a new instance of <see cref="RequirePermissionAttribute"/>.
    /// </summary>
    /// <param name="permission">The required permission name.</param>
    public RequirePermissionAttribute(string permission)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);
        Permission = permission;
    }

    /// <summary>Gets the required permission name.</summary>
    public string Permission { get; }
}
