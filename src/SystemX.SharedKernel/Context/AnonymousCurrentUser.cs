using System;
using System.Collections.Generic;

namespace SystemX.SharedKernel.Context;

/// <summary>
/// Default <see cref="ICurrentUser"/> representing an unauthenticated / anonymous caller.
/// </summary>
public sealed class AnonymousCurrentUser : ICurrentUser
{
    /// <summary>
    /// Shared singleton instance.
    /// </summary>
    public static readonly AnonymousCurrentUser Instance = new();

    /// <inheritdoc />
    public string? Id => null;

    /// <inheritdoc />
    public bool IsAuthenticated => false;

    /// <inheritdoc />
    public string? UserName => null;

    /// <inheritdoc />
    public string? Email => null;

    /// <inheritdoc />
    public IReadOnlyCollection<string> Roles => Array.Empty<string>();

    /// <inheritdoc />
    public IReadOnlyCollection<string> Permissions => Array.Empty<string>();

    /// <inheritdoc />
    public bool IsInRole(string role) => false;

    /// <inheritdoc />
    public bool HasPermission(string permission) => false;

    /// <inheritdoc />
    public string? FindClaim(string claimType) => null;
}
