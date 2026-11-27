using System;
using FluentValidation;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Tenancy;

namespace SystemX.Application.Validation;

/// <summary>
/// FluentValidation <see cref="IRuleBuilder{T, TProperty}"/> extensions for <c>SystemX.SharedKernel</c> types.
/// </summary>
public static class RuleBuilderExtensions
{
    /// <summary>
    /// Validates that a <see cref="Guid"/> identifier is not <see cref="Guid.Empty"/>.
    /// </summary>
    public static IRuleBuilderOptions<T, Guid> MustBeValidId<T>(this IRuleBuilder<T, Guid> ruleBuilder)
    {
        Guard.Against.Null(ruleBuilder);
        return ruleBuilder
            .NotEmpty()
            .WithMessage("Identifier must not be empty.");
    }

    /// <summary>
    /// Validates that a <see cref="string"/> identifier is not null or whitespace.
    /// </summary>
    public static IRuleBuilderOptions<T, string?> MustBeValidId<T>(this IRuleBuilder<T, string?> ruleBuilder)
    {
        Guard.Against.Null(ruleBuilder);
        return ruleBuilder
            .NotEmpty()
            .WithMessage("Identifier must not be empty.");
    }

    /// <summary>
    /// Validates that a <see cref="TenantId"/> is neither <see cref="TenantId.Empty"/> nor whitespace.
    /// </summary>
    public static IRuleBuilderOptions<T, TenantId> MustBeValidTenantId<T>(this IRuleBuilder<T, TenantId> ruleBuilder)
    {
        Guard.Against.Null(ruleBuilder);
        return ruleBuilder
            .Must(id => !id.IsEmpty && !string.IsNullOrWhiteSpace(id.Value))
            .WithMessage("TenantId must not be empty.");
    }

    /// <summary>
    /// Validates a primitive input property using a SharedKernel value-object <c>Create</c> factory returning <see cref="Result{TValueObject}"/>.
    /// </summary>
    public static IRuleBuilderOptionsConditions<T, TInput> MustBeValueObject<T, TValueObject, TInput>(
        this IRuleBuilder<T, TInput> ruleBuilder,
        Func<TInput, Result<TValueObject>> factory)
    {
        Guard.Against.Null(ruleBuilder);
        Guard.Against.Null(factory);

        return ruleBuilder.Custom((value, context) =>
        {
            Result<TValueObject> result = factory(value);
            if (result.IsFailure)
            {
                foreach (Error error in result.GetErrors())
                {
                    context.AddFailure(new FluentValidation.Results.ValidationFailure(
                        context.PropertyPath,
                        error.Message)
                    {
                        ErrorCode = error.Code,
                    });
                }
            }
        });
    }
}
