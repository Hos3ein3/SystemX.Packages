using System.Collections.Generic;

namespace SystemX.SharedKernel.Context;

/// <summary>
/// Provides read-only access to the current authenticated user's identity and claims without coupling to ASP.NET or <c>ClaimsPrincipal</c>.
/// Audit fields (<c>CreatedBy</c>, <c>ModifiedBy</c>, etc.) are populated from <see cref="ICurrentUser{TUserId}"/>,
/// falling back to a system-user identifier (for example <c>"system"</c>) when unauthenticated.
/// </summary>
/// <typeparam name="TUserId">The user identifier type.</typeparam>
public interface ICurrentUser<out TUserId>
{
    /// <summary>
    /// Gets the current user identifier, or <see langword="default"/> when unauthenticated.
    /// </summary>
    TUserId? Id { get; }

    /// <summary>
    /// Gets a value indicating whether the current caller is authenticated.
    /// </summary>
    bool IsAuthenticated { get; }

    /// <summary>
    /// Gets the current user's username, if available.
    /// </summary>
    string? UserName { get; }

    /// <summary>
    /// Gets the current user's email address, if available.
    /// </summary>
    string? Email { get; }

    /// <summary>
    /// Gets the roles assigned to the current user.
    /// </summary>
    IReadOnlyCollection<string> Roles { get; }

    /// <summary>
    /// Gets the permissions granted to the current user.
    /// </summary>
    IReadOnlyCollection<string> Permissions { get; }

    /// <summary>
    /// Determines whether the current user belongs to <paramref name="role"/>.
    /// </summary>
    bool IsInRole(string role);

    /// <summary>
    /// Determines whether the current user has <paramref name="permission"/>.
    /// </summary>
    bool HasPermission(string permission);

    /// <summary>
    /// Finds the value of the first claim with the specified <paramref name="claimType"/>, or <see langword="null"/>.
    /// </summary>
    string? FindClaim(string claimType);
}
