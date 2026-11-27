using System;
using System.Diagnostics.CodeAnalysis;
using SystemX.Application.Exceptions;
using SystemX.Persistence.Errors;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;

namespace SystemX.Persistence.Exceptions;

/// <summary>
/// Maps persistence exceptions via <see cref="IPersistenceExceptionClassifier"/> to sanitized
/// <see cref="Error"/> instances without exposing SQL text or connection strings.
/// </summary>
public sealed class PersistenceExceptionMapper : IExceptionToErrorMapper
{
    private readonly IPersistenceExceptionClassifier _classifier;

    /// <summary>
    /// Initializes a new instance of <see cref="PersistenceExceptionMapper"/>.
    /// </summary>
    public PersistenceExceptionMapper(IPersistenceExceptionClassifier classifier)
    {
        _classifier = Guard.Against.Null(classifier);
    }

    /// <inheritdoc />
    public bool TryMap(Exception exception, [MaybeNullWhen(false)] out Error error)
    {
        Guard.Against.Null(exception);

        if (exception is TenantMismatchException)
        {
            error = Error.Forbidden(
                PersistenceErrors.TenantMismatch,
                "Operation is forbidden due to a tenant mismatch.");
            return true;
        }

        PersistenceFailure failure = _classifier.Classify(exception);
        switch (failure)
        {
            case PersistenceFailure.Concurrency:
                error = Error.Conflict(
                    PersistenceErrors.ConcurrencyConflict,
                    "The record was modified by another operation.");
                return true;

            case PersistenceFailure.UniqueConstraint:
                error = Error.Conflict(
                    PersistenceErrors.UniqueConstraintViolation,
                    "A record with the same unique key already exists.");
                return true;

            case PersistenceFailure.ForeignKey:
                error = Error.Conflict(
                    PersistenceErrors.ForeignKeyViolation,
                    "The operation violates a referential integrity constraint.");
                return true;

            case PersistenceFailure.Deadlock:
                error = Error.Unexpected(
                    PersistenceErrors.Deadlock,
                    "A transient database deadlock occurred. Please retry.");
                return true;

            case PersistenceFailure.Timeout:
                error = Error.Unexpected(
                    PersistenceErrors.Timeout,
                    "The persistence operation timed out. Please retry.");
                return true;

            case PersistenceFailure.Transient:
                error = Error.Unexpected(
                    PersistenceErrors.TransientFailure,
                    "A transient persistence error occurred. Please retry.");
                return true;

            default:
                error = null;
                return false;
        }
    }
}
