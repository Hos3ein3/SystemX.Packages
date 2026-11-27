using FluentValidation;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Querying;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Specifications;

namespace SystemX.Application.Validation;

/// <summary>
/// FluentValidation validator for <see cref="ListRequest"/> that validates paging, sorts, and filters
/// against a whitelisted <see cref="FieldMap{T}"/>.
/// </summary>
/// <typeparam name="T">The entity type mapped by <see cref="FieldMap{T}"/>.</typeparam>
public sealed class ListRequestValidator<T> : AbstractValidator<ListRequest>
{
    /// <summary>
    /// Initializes a new instance of <see cref="ListRequestValidator{T}"/>.
    /// </summary>
    public ListRequestValidator(FieldMap<T> fieldMap)
    {
        Guard.Against.Null(fieldMap);

        RuleFor(x => x.Page).SetValidator(new PageRequestValidator());
        RuleForEach(x => x.Sorts).SetValidator(new SortDescriptorValidator());

        RuleFor(x => x).Custom((request, context) =>
        {
            Result<ListSpecification<T>> specResult = ListSpecification<T>.From(request, fieldMap);
            if (specResult.IsFailure)
            {
                foreach (Error error in specResult.GetErrors())
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        string.Empty,
                        error.Message)
                    {
                        ErrorCode = error.Code,
                    });
                }
            }
        });
    }
}
