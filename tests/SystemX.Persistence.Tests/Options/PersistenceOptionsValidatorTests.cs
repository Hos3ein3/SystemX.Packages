using System;
using System.Linq;
using Microsoft.Extensions.Options;
using SystemX.Persistence.Options;
using Xunit;

namespace SystemX.Persistence.Tests.Options;

public sealed class PersistenceOptionsValidatorTests
{
    [Fact]
    public void Validate_ValidOptions_Succeeds()
    {
        PersistenceOptionsValidator validator = new();
        ValidateOptionsResult result = validator.Validate(null, new PersistenceOptions());
        Assert.True(result.Succeeded);
    }

    [Fact]
    public void Validate_InvalidOptions_FailsWithClearMessages()
    {
        PersistenceOptionsValidator validator = new();
        PersistenceOptions bad = new()
        {
            DefaultSchema = " ",
            SystemUserFallback = "",
            SlowCommandThreshold = TimeSpan.Zero,
        };

        ValidateOptionsResult result = validator.Validate(null, bad);
        Assert.True(result.Failed);
        Assert.Equal(3, result.Failures.Count());
    }
}
