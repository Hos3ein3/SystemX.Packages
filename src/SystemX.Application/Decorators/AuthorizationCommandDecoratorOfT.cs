using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Decorators;

/// <summary>
/// Decorator that enforces <see cref="Security.RequirePermissionAttribute"/> on commands using <see cref="ICurrentUser"/>.
/// </summary>
public sealed class AuthorizationCommandDecorator<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ICommandHandler<TCommand, TResponse> _inner;
    private readonly ICurrentUser _currentUser;

    /// <summary>Initializes a new instance of <see cref="AuthorizationCommandDecorator{TCommand, TResponse}"/>.</summary>
    public AuthorizationCommandDecorator(ICommandHandler<TCommand, TResponse> inner, ICurrentUser currentUser)
    {
        _inner = Guard.Against.Null(inner);
        _currentUser = Guard.Against.Null(currentUser);
    }

    /// <inheritdoc />
    public ValueTask<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        Error? authError = DecoratorHelpers.CheckAuthorization<TCommand>(_currentUser);
        return authError is not null
            ? ValueTask.FromResult<Result<TResponse>>(authError)
            : _inner.HandleAsync(command, cancellationToken);
    }
}
