using System;

namespace SystemX.Persistence.Exceptions;

/// <summary>
/// Provider-neutral fallback <see cref="IPersistenceExceptionClassifier"/> handling standard .NET timeout exceptions.
/// </summary>
public sealed class DefaultPersistenceExceptionClassifier : IPersistenceExceptionClassifier
{
    /// <inheritdoc />
    public PersistenceFailure Classify(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is TimeoutException)
        {
            return PersistenceFailure.Timeout;
        }

        return PersistenceFailure.Unknown;
    }
}
