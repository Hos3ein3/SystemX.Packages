using System.Threading;
using System.Threading.Tasks;
using SystemX.SharedKernel.Context;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Results;

namespace SystemX.Application.Decorators;

/// <summary>
/// Decorator that enforces <see cref="Security.RequirePermissionAttribute"/> on queries using <see cref="ICurrentUser"/>.
/// </summary>
public sealed class AuthorizationQueryDecorator<TQuery, TResponse> : IQueryHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    private readonly IQueryHandler<TQuery, TResponse> _inner;
    private readonly ICurrentUser _currentUser;

    /// <summary>Initializes a new instance of <see cref="AuthorizationQueryDecorator{TQuery, TResponse}"/>.</summary>
    public AuthorizationQueryDecorator(IQueryHandler<TQuery, TResponse> inner, ICurrentUser currentUser)
    {
        _inner = Guard.Against.Null(inner);
        _currentUser = Guard.Against.Null(currentUser);
    }

    /// <inheritdoc />
    public ValueTask<Result<TResponse>> HandleAsync(TQuery query, CancellationToken cancellationToken = default)
    {
        Error? authError = DecoratorHelpers.CheckAuthorization<TQuery>(_currentUser);
        return authError is not null
            ? ValueTask.FromResult<Result<TResponse>>(authError)
            : _inner.HandleAsync(query, cancellationToken);
    }
}
