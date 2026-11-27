using System;
using System.Diagnostics.CodeAnalysis;
using SystemX.SharedKernel.Domain;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Exceptions;

/// <summary>
/// Maps <see cref="BusinessRuleValidationException"/> and <see cref="BaseDomainException"/> to <see cref="Error"/> instances.
/// </summary>
public sealed class DomainExceptionMapper : IExceptionToErrorMapper
{
    /// <inheritdoc />
    public bool TryMap(Exception exception, [MaybeNullWhen(false)] out Error error)
    {
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is BusinessRuleValidationException ruleEx)
        {
            error = Error.Validation(ruleEx.Code, ruleEx.Message);
            return true;
        }

        if (exception is BaseDomainException domainEx)
        {
            error = Error.Failure(domainEx.Code, domainEx.Message);
            return true;
        }

        error = null;
        return false;
    }
}
