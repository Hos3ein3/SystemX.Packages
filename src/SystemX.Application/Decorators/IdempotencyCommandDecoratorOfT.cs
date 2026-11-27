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
/// Decorator that enforces <see cref="IIdempotentRequest"/> rules via <see cref="IIdempotencyStore"/>
/// and replays serialized responses for matching keys and hashes.
/// </summary>
public sealed class IdempotencyCommandDecorator<TCommand, TResponse> : ICommandHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    private readonly ICommandHandler<TCommand, TResponse> _inner;
    private readonly IIdempotencyStore _store;
    private readonly IMessageSerializer _serializer;
    private readonly IClock _clock;
    private readonly TimeSpan _expiration;

    /// <summary>Initializes a new instance of <see cref="IdempotencyCommandDecorator{TCommand, TResponse}"/>.</summary>
    public IdempotencyCommandDecorator(
        ICommandHandler<TCommand, TResponse> inner,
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
    public async ValueTask<Result<TResponse>> HandleAsync(TCommand command, CancellationToken cancellationToken = default)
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

            if (existing.Status == IdempotencyStatus.Completed && existing.ResponsePayload is not null)
            {
                object? deserialized = _serializer.Deserialize(existing.ResponsePayload, typeof(TResponse));
                if (deserialized is TResponse typed)
                {
                    return typed;
                }
            }

            return ApplicationErrors.IdempotencyConflictError($"Previous execution for key '{key}' failed.");
        }

        try
        {
            Result<TResponse> result = await _inner.HandleAsync(command, cancellationToken).ConfigureAwait(false);
            if (result.TryGetValue(out TResponse? value))
            {
                string payload = _serializer.Serialize(value);
                await _store.CompleteAsync(key, IdempotencyStatus.Completed, payload, cancellationToken).ConfigureAwait(false);
            }
            else
            {
                await _store.CompleteAsync(key, IdempotencyStatus.Failed, null, cancellationToken).ConfigureAwait(false);
            }

            return result;
        }
        catch
        {
            await _store.CompleteAsync(key, IdempotencyStatus.Failed, null, CancellationToken.None).ConfigureAwait(false);
            throw;
        }
    }
}
