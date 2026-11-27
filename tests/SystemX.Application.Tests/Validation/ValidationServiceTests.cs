using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Application.Options;
using SystemX.Application.Validation;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Markers;
using SystemX.SharedKernel.Results;
using Xunit;

namespace SystemX.Application.Tests.Validation;

public sealed class ValidationServiceTests
{
    private sealed record NonPiiRequest(string Code) : ICommand;
    private sealed record PiiRequest(string Email) : ICommand, IPersonalData;

    private sealed class NonPiiFluentValidator : AbstractValidator<NonPiiRequest>
    {
        public NonPiiFluentValidator()
        {
            RuleFor(x => x.Code).NotEmpty().WithErrorCode("Orders.CodeRequired").WithMessage("Code is required");
            RuleFor(x => x.Code).MinimumLength(3).WithSeverity(Severity.Warning).WithMessage("Short code");
        }
    }

    private sealed class NonPiiDuplicateRequestValidator : IRequestValidator<NonPiiRequest>
    {
        public ValueTask<IReadOnlyList<Error>> ValidateAsync(NonPiiRequest request, CancellationToken cancellationToken = default)
        {
            List<Error> errors = [];
            if (string.IsNullOrEmpty(request.Code))
            {
                // Duplicate code+message+propertyName should be deduplicated
                errors.Add(Error.Validation(
                    "Orders.CodeRequired",
                    "Code is required",
                    new Dictionary<string, object?> { ["propertyName"] = "Code" }));
                errors.Add(Error.Validation("Orders.ExtraRule", "Extra check failed"));
            }

            return ValueTask.FromResult<IReadOnlyList<Error>>(errors);
        }
    }

    private sealed class PiiFluentValidator : AbstractValidator<PiiRequest>
    {
        public PiiFluentValidator()
        {
            RuleFor(x => x.Email).EmailAddress().WithMessage("Invalid email");
        }
    }

    [Fact]
    public async Task GetErrorsAsync_MergesFluentAndRequestValidators_AndDeduplicates()
    {
        ServiceCollection services = new();
        services.AddScoped<IValidator<NonPiiRequest>, NonPiiFluentValidator>();
        services.AddScoped<IRequestValidator<NonPiiRequest>, NonPiiDuplicateRequestValidator>();
        services.Configure<ApplicationOptions>(o =>
        {
            o.FluentValidation.IncludeWarnings = false;
            o.FluentValidation.Culture = CultureInfo.InvariantCulture;
        });

        using ServiceProvider sp = services.BuildServiceProvider();
        ValidationService svc = new(sp, sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<ApplicationOptions>>());

        Result result = await svc.ValidateAsync(new NonPiiRequest(""));
        Assert.True(result.IsFailure);
        IReadOnlyList<Error> errors = result.GetErrors();
        Assert.Equal(2, errors.Count);
        Assert.Contains(errors, e => e.Code == "Orders.CodeRequired");
        Assert.Contains(errors, e => e.Code == "Orders.ExtraRule");
    }

    [Fact]
    public async Task GetErrorsAsync_DoesNotIncludeAttemptedValueForPersonalData()
    {
        ServiceCollection services = new();
        services.AddScoped<IValidator<PiiRequest>, PiiFluentValidator>();
        services.AddScoped<IValidator<NonPiiRequest>, NonPiiFluentValidator>();

        using ServiceProvider sp = services.BuildServiceProvider();
        ValidationService svc = new(sp);

        IReadOnlyList<Error> piiErrors = await svc.GetErrorsAsync(new PiiRequest("secret-bad-email"));
        Assert.Single(piiErrors);
        Assert.NotNull(piiErrors[0].Metadata);
        Assert.False(piiErrors[0].Metadata!.ContainsKey("attemptedValue"));

        IReadOnlyList<Error> nonPiiErrors = await svc.GetErrorsAsync(new NonPiiRequest(""));
        Assert.Single(nonPiiErrors);
        Assert.True(nonPiiErrors[0].Metadata!.ContainsKey("attemptedValue"));
    }
}
