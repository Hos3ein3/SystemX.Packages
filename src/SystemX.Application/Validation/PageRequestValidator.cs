using FluentValidation;
using SystemX.SharedKernel.Querying;

namespace SystemX.Application.Validation;

/// <summary>
/// FluentValidation validator for <see cref="PageRequest"/>.
/// </summary>
public sealed class PageRequestValidator : AbstractValidator<PageRequest>
{
    /// <summary>
    /// Initializes a new instance of <see cref="PageRequestValidator"/>.
    /// </summary>
    public PageRequestValidator()
    {
        RuleFor(x => x.PageNumber).GreaterThanOrEqualTo(1);
        RuleFor(x => x.PageSize).InclusiveBetween(1, PageRequest.MaxPageSize);
    }
}
