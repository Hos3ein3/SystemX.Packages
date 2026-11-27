using System;
using System.Collections.Generic;
using Microsoft.Extensions.Options;

namespace SystemX.Persistence.Options;

/// <summary>
/// Validates <see cref="PersistenceOptions"/> at startup, failing fast with clear error messages.
/// </summary>
public sealed class PersistenceOptionsValidator : IValidateOptions<PersistenceOptions>
{
    /// <inheritdoc />
    public ValidateOptionsResult Validate(string? name, PersistenceOptions options)
    {
        if (options is null)
        {
            return ValidateOptionsResult.Fail("PersistenceOptions must not be null.");
        }

        List<string> failures = [];

        if (string.IsNullOrWhiteSpace(options.DefaultSchema))
        {
            failures.Add("PersistenceOptions.DefaultSchema must not be empty or whitespace.");
        }

        if (string.IsNullOrWhiteSpace(options.SystemUserFallback))
        {
            failures.Add("PersistenceOptions.SystemUserFallback must not be empty or whitespace.");
        }

        if (options.SlowCommandThreshold <= TimeSpan.Zero)
        {
            failures.Add("PersistenceOptions.SlowCommandThreshold must be greater than TimeSpan.Zero.");
        }

        return failures.Count > 0
            ? ValidateOptionsResult.Fail(failures)
            : ValidateOptionsResult.Success;
    }
}
