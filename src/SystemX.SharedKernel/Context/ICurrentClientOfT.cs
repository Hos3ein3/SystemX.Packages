using System.Collections.Generic;

namespace SystemX.SharedKernel.Context;

/// <summary>
/// Provides read-only access to the current OAuth/API client application identity.
/// </summary>
/// <typeparam name="TClientId">The client identifier type.</typeparam>
public interface ICurrentClient<out TClientId>
{
    /// <summary>
    /// Gets the client identifier, or <see langword="default"/> when no client is present.
    /// </summary>
    TClientId? ClientId { get; }

    /// <summary>
    /// Gets the client display name, if available.
    /// </summary>
    string? ClientName { get; }

    /// <summary>
    /// Gets the scopes granted to the client.
    /// </summary>
    IReadOnlyCollection<string> Scopes { get; }

    /// <summary>
    /// Gets a value indicating whether the client is confidential.
    /// </summary>
    bool IsConfidential { get; }

    /// <summary>
    /// Determines whether the client has been granted <paramref name="scope"/>.
    /// </summary>
    bool HasScope(string scope);
}
