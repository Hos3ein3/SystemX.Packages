using System;

namespace SystemX.SharedKernel.Domain;

/// <summary>
/// Base exception for domain-layer errors and invariant violations.
/// </summary>
public class BaseDomainException : Exception
{
    /// <summary>
    /// Gets the machine-readable error code associated with this exception.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="BaseDomainException"/>.
    /// </summary>
    /// <param name="message">The exception message.</param>
    /// <param name="code">An optional machine-readable error code (defaults to <c>Domain.Error</c>).</param>
    /// <param name="innerException">An optional inner exception.</param>
    public BaseDomainException(string message, string code = "Domain.Error", Exception? innerException = null)
        : base(message, innerException)
    {
        Code = code;
    }
}
