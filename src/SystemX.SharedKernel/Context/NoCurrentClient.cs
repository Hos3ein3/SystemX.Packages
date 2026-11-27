using System;
using System.Collections.Generic;

namespace SystemX.SharedKernel.Context;

/// <summary>
/// Default <see cref="ICurrentClient"/> representing the absence of an authenticated client.
/// </summary>
public sealed class NoCurrentClient : ICurrentClient
{
    /// <summary>
    /// Shared singleton instance.
    /// </summary>
    public static readonly NoCurrentClient Instance = new();

    /// <inheritdoc />
    public string? ClientId => null;

    /// <inheritdoc />
    public string? ClientName => null;

    /// <inheritdoc />
    public IReadOnlyCollection<string> Scopes => Array.Empty<string>();

    /// <inheritdoc />
    public bool IsConfidential => false;

    /// <inheritdoc />
    public bool HasScope(string scope) => false;
}
