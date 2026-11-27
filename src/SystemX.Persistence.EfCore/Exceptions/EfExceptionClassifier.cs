using System;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.Exceptions;

namespace SystemX.Persistence.EfCore.Exceptions;

/// <summary>
/// Base EF Core <see cref="IPersistenceExceptionClassifier"/> that classifies
/// <see cref="DbUpdateConcurrencyException"/> as <see cref="PersistenceFailure.Concurrency"/>.
/// Database-provider add-ons can subclass or wrap this to classify provider-specific error codes.
/// </summary>
public class EfExceptionClassifier : IPersistenceExceptionClassifier
{
    private static readonly DefaultPersistenceExceptionClassifier Fallback = new();

    /// <inheritdoc />
    public virtual PersistenceFailure Classify(Exception exception)
    {
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is DbUpdateConcurrencyException)
        {
            return PersistenceFailure.Concurrency;
        }

        return Fallback.Classify(exception);
    }
}
