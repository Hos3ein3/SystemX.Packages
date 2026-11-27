using System;
using System.Diagnostics.CodeAnalysis;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Exceptions;

/// <summary>
/// Maps an exception (such as a persistence concurrency exception) to a structured <see cref="Error"/>.
/// </summary>
public interface IExceptionToErrorMapper
{
    /// <summary>
    /// Attempts to map <paramref name="exception"/> to an <see cref="Error"/>.
    /// </summary>
    /// <param name="exception">The thrown exception.</param>
    /// <param name="error">The mapped error when this method returns <see langword="true"/>.</param>
    /// <returns><see langword="true"/> if the exception was mapped; otherwise <see langword="false"/>.</returns>
    bool TryMap(Exception exception, [MaybeNullWhen(false)] out Error error);
}
