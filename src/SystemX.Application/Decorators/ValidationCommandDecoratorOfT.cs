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
/// Decorator that runs <see cref="IValidationService"/> for commands marked <see cref="IValidatedRequest"/>
/// (or all commands when <see cref="ApplicationOptions.ValidateAllRequests"/> is <see langword="true"/>).
/// </summary>
public sealed class ValidationCommandDecorator<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ICommandHandler<TCommand, TResponse> _inner;
    private readonly IValidationService _validationService;
    private readonly bool _validateAll;

    /// <summary>Initializes a new instance of <see cref="ValidationCommandDecorator{TCommand, TResponse}"/>.</summary>
    public ValidationCommandDecorator(
        ICommandHandler<TCommand, TResponse> inner,
        IValidationService validationService,
        IOptions<ApplicationOptions>? options = null)
    {
        _inner = Guard.Against.Null(inner);
        _validationService = Guard.Against.Null(validationService);
        _validateAll = options?.Value.ValidateAllRequests ?? false;
    }

    /// <inheritdoc />
    public async ValueTask<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        if (_validateAll || command is IValidatedRequest)
        {
            Result validation = await _validationService.ValidateAsync(command, cancellationToken).ConfigureAwait(false);
            if (validation.IsFailure)
            {
                return Result<TResponse>.Fail(validation.GetErrors());
            }
        }

        return await _inner.HandleAsync(command, cancellationToken).ConfigureAwait(false);
    }
}
