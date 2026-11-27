using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using SystemX.Application.Errors;
using SystemX.Application.Options;
using SystemX.SharedKernel.Cqrs;
using SystemX.SharedKernel.Guards;
using SystemX.SharedKernel.Idempotency;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;

namespace SystemX.Application.Decorators;

/// <summary>
/// Decorator that enforces <see cref="IIdempotentRequest"/> rules via <see cref="IIdempotencyStore"/>.
/// </summary>
public sealed class IdempotencyCommandDecorator<TCommand> : ICommandHandler<TCommand>
    where TCommand : ICommand
{
    private readonly ICommandHandler<TCommand> _inner;
    private readonly IIdempotencyStore _store;
    private readonly IMessageSerializer _serializer;
    private readonly IClock _clock;
    private readonly TimeSpan _expiration;

    /// <summary>Initializes a new instance of <see cref="IdempotencyCommandDecorator{TCommand}"/>.</summary>
    public IdempotencyCommandDecorator(
        ICommandHandler<TCommand> inner,
        IIdempotencyStore store,
        IMessageSerializer serializer,
        IClock clock,
        IOptions<ApplicationOptions>? options = null)
    {
        _inner = Guard.Against.Null(inner);
        _store = Guard.Against.Null(store);
        _serializer = Guard.Against.Null(serializer);
        _clock = Guard.Against.Null(clock);
        _expiration = options?.Value.IdempotencyExpiration ?? TimeSpan.FromHours(24);
    }

    /// <inheritdoc />
    public async ValueTask<Result> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
    {
        if (command is not IIdempotentRequest idempotent)
        {
            return await _inner.HandleAsync(command, cancellationToken).ConfigureAwait(false);
        }

        string key = idempotent.IdempotencyKey;
        string requestHash = DecoratorHelpers.ComputeRequestHash(command, _serializer);
        bool acquired = await _store.TryBeginAsync(
            key,
            typeof(TCommand).Name,
            requestHash,
            _clock.UtcNow.Add(_expiration),
            cancellationToken).ConfigureAwait(false);

        if (!acquired)
        {
            IIdempotencyRecord? existing = await _store.GetAsync(key, cancellationToken).ConfigureAwait(false);
            if (existing is null || existing.Status == IdempotencyStatus.InProgress)
            {
                return ApplicationErrors.IdempotencyConflictError($"Request with key '{key}' is already in progress.");
            }

            if (!string.Equals(existing.RequestHash, requestHash, StringComparison.Ordinal))
            {
                return ApplicationErrors.IdempotencyConflictError($"Idempotency key '{key}' was reused with a different request payload.");
            }

            return existing.Status == IdempotencyStatus.Completed
                ? Result.Success()
                : ApplicationErrors.IdempotencyConflictError($"Previous execution for key '{key}' failed.");
        }

        try
        {
            Result result = await _inner.HandleAsync(command, cancellationToken).ConfigureAwait(false);
            IdempotencyStatus status = result.IsSuccess ? IdempotencyStatus.Completed : IdempotencyStatus.Failed;
            await _store.CompleteAsync(key, status, null, cancellationToken).ConfigureAwait(false);
            return result;
        }
        catch
        {
            await _store.CompleteAsync(key, IdempotencyStatus.Failed, null, CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }
}
