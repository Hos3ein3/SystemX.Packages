using FluentValidation;
using SystemX.SharedKernel.Querying;

namespace SystemX.Application.Validation;

/// <summary>
/// FluentValidation validator for <see cref="SortDescriptor"/>.
/// </summary>
public sealed class SortDescriptorValidator : AbstractValidator<SortDescriptor>
{
    /// <summary>
    /// Initializes a new instance of <see cref="SortDescriptorValidator"/>.
    /// </summary>
    public SortDescriptorValidator()
    {
        RuleFor(x => x.Field).NotEmpty();
        RuleFor(x => x.Direction).IsInEnum();
    }
}
