using System.Collections;
using FluentValidation;
using SystemX.SharedKernel.Querying;

namespace SystemX.Application.Validation;

/// <summary>
/// FluentValidation validator for <see cref="FilterDescriptor"/> checking operator and value requirements.
/// </summary>
public sealed class FilterDescriptorValidator : AbstractValidator<FilterDescriptor>
{
    /// <summary>
    /// Initializes a new instance of <see cref="FilterDescriptorValidator"/>.
    /// </summary>
    public FilterDescriptorValidator()
    {
        RuleFor(x => x.Field).NotEmpty();
        RuleFor(x => x.Operator).IsInEnum();

        RuleFor(x => x.Value)
            .NotNull()
            .When(x => x.Operator is not (FilterOperator.IsNull or FilterOperator.IsNotNull))
            .WithMessage("Filter value is required for the selected operator.");

        RuleFor(x => x.SecondValue)
            .NotNull()
            .When(x => x.Operator == FilterOperator.Between)
            .WithMessage("SecondValue is required for the Between operator.");

        RuleFor(x => x.Value)
            .Must(v => v is IEnumerable and not string)
            .When(x => x.Operator == FilterOperator.In && x.Value is not null)
            .WithMessage("Value must be a collection for the In operator.");
    }
}
