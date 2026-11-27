using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using SystemX.Application.Options;
using SystemX.Application.Validation;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Pipeline;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Decorators;

/// <summary>
/// Decorator that runs <see cref="IValidationService"/> for queries marked <see cref="IValidatedRequest"/>
/// (or all queries when <see cref="ApplicationOptions.ValidateAllRequests"/> is <see langword="true"/>).
/// </summary>
public sealed class ValidationQueryDecorator<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    private readonly IQueryHandler<TQuery, TResponse> _inner;
    private readonly IValidationService _validationService;
    private readonly bool _validateAll;

    /// <summary>Initializes a new instance of <see cref="ValidationQueryDecorator{TQuery, TResponse}"/>.</summary>
    public ValidationQueryDecorator(
        IQueryHandler<TQuery, TResponse> inner,
        IValidationService validationService,
        IOptions<ApplicationOptions>? options = null)
    {
        _inner = Guard.Against.Null(inner);
        _validationService = Guard.Against.Null(validationService);
        _validateAll = options?.Value.ValidateAllRequests ?? false;
    }

    /// <inheritdoc />
    public async ValueTask<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default)
    {
        if (_validateAll || query is IValidatedRequest)
        {
            Result validation = await _validationService.ValidateAsync(query, cancellationToken).ConfigureAwait(false);
            if (validation.IsFailure)
            {
                return Result<TResponse>.Fail(validation.GetErrors());
            }
        }

        return await _inner.HandleAsync(query, cancellationToken).ConfigureAwait(false);
    }
}
