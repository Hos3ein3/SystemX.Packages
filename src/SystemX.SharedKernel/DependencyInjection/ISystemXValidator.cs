using System.Collections.Generic;

namespace SystemX.SharedKernel.DependencyInjection;

/// <summary>
/// Validates SystemX module registrations and configuration at startup.
/// </summary>
public interface ISystemXValidator
{
    /// <summary>
    /// Validates the registered SystemX configuration and returns any error messages.
    /// </summary>
    IReadOnlyList<string> Validate();
}
