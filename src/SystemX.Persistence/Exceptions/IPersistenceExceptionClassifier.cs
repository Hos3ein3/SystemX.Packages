using System;

namespace SystemX.Persistence.Exceptions;

/// <summary>
/// Classifies a persistence exception into a provider-neutral <see cref="PersistenceFailure"/> category.
/// Provider add-ons implement this interface to detect provider-specific error codes.
/// </summary>
public interface IPersistenceExceptionClassifier
{
    /// <summary>
    /// Classifies <paramref name="exception"/>.
    /// </summary>
    PersistenceFailure Classify(Exception exception);
}
