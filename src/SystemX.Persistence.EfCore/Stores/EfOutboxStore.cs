using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.EfCore.Entities;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Time;

namespace SystemX.Persistence.EfCore.Stores;

/// <summary>
/// EF Core implementation of <see cref="IOutboxStore"/>.
/// <see cref="AddAsync"/> stages rows into the active <see cref="DbContext"/> without saving
/// so they participate in the caller's transaction.
/// </summary>
public sealed class EfOutboxStore : IOutboxStore
{
    private readonly DbContext _dbContext;
    private readonly IClock _clock;
    private readonly IIdGenerator<string> _tokenGenerator;

    /// <summary>
    /// Initializes a new instance of <see cref="EfOutboxStore"/>.
    /// </summary>
    public EfOutboxStore(
        DbContext dbContext,
        IClock clock,
        IIdGenerator<string>? tokenGenerator = null)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _tokenGenerator = tokenGenerator ?? new StringIdGenerator(clock);
    }

    /// <inheritdoc />
    public async ValueTask AddAsync(IOutboxMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        OutboxMessageEntity entity = message as OutboxMessageEntity ?? new OutboxMessageEntity
        {
            Id = message.Id,
            Type = message.Type,
            Payload = message.Payload,
            OccurredOnUtc = message.OccurredOnUtc,
            ProcessedOnUtc = message.ProcessedOnUtc,
            RetryCount = message.RetryCount,
            Error = message.Error,
            Status = message.Status,
            CorrelationId = message.CorrelationId,
            CausationId = message.CausationId,
            TraceId = message.TraceId,
            TenantId = message.TenantId,
            EventVersion = message.EventVersion,
            NextAttemptOnUtc = message.NextAttemptOnUtc,
            ConcurrencyToken = string.IsNullOrWhiteSpace(message.ConcurrencyToken)
                ? _tokenGenerator.NewId()
                : message.ConcurrencyToken,
        };

        await _dbContext.Set<OutboxMessageEntity>().AddAsync(entity, cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask<IReadOnlyList<IOutboxMessage>> GetPendingAsync(
        int batchSize,
        CancellationToken cancellationToken = default)
    {
        DateTimeOffset now = _clock.UtcNow;
        return await _dbContext.Set<OutboxMessageEntity>()
            .AsNoTracking()
            .Where(x => (x.Status == OutboxStatus.Pending || x.Status == OutboxStatus.Failed) &&
                        (x.NextAttemptOnUtc == null || x.NextAttemptOnUtc <= now) &&
                        (x.LockedUntilUtc == null || x.LockedUntilUtc <= now))
            .OrderBy(x => x.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Optimistically claims up to <paramref name="batchSize"/> processable outbox messages
    /// using <c>LockToken</c>, <c>LockedUntilUtc</c>, and <c>ConcurrencyToken</c>.
    /// Provider-specific implementations may replace this with <c>FOR UPDATE SKIP LOCKED</c> / <c>UPDLOCK, READPAST</c>.
    /// </summary>
    public async ValueTask<IReadOnlyList<OutboxMessageEntity>> ClaimPendingAsync(
        int batchSize,
        TimeSpan leaseDuration,
        string lockToken,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(lockToken);

        DateTimeOffset now = _clock.UtcNow;
        DateTimeOffset leaseUntil = now.Add(leaseDuration);

        List<OutboxMessageEntity> candidates = await _dbContext.Set<OutboxMessageEntity>()
            .Where(x => (x.Status == OutboxStatus.Pending || x.Status == OutboxStatus.Failed) &&
                        (x.NextAttemptOnUtc == null || x.NextAttemptOnUtc <= now) &&
                        (x.LockedUntilUtc == null || x.LockedUntilUtc <= now))
            .OrderBy(x => x.Id)
            .Take(batchSize)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);

        if (candidates.Count == 0)
        {
            return candidates;
        }

        List<OutboxMessageEntity> claimed = [];
        foreach (OutboxMessageEntity candidate in candidates)
        {
            candidate.Status = OutboxStatus.Processing;
            candidate.LockToken = lockToken;
            candidate.LockedUntilUtc = leaseUntil;
            candidate.ConcurrencyToken = _tokenGenerator.NewId();
            claimed.Add(candidate);
        }

        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return claimed;
    }

    /// <inheritdoc />
    public async ValueTask MarkProcessedAsync(
        Guid messageId,
        DateTimeOffset processedOnUtc,
        CancellationToken cancellationToken = default)
    {
        OutboxMessageEntity? entity = await _dbContext.Set<OutboxMessageEntity>()
            .FirstOrDefaultAsync(x => x.Id == messageId, cancellationToken)
            .ConfigureAwait(false);

        if (entity is null)
        {
            return;
        }

        entity.Status = OutboxStatus.Processed;
        entity.ProcessedOnUtc = processedOnUtc;
        entity.LockToken = null;
        entity.LockedUntilUtc = null;
        entity.Error = null;
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask MarkFailedAsync(
        Guid messageId,
        string error,
        DateTimeOffset? nextAttemptOnUtc,
        CancellationToken cancellationToken = default)
    {
        OutboxMessageEntity? entity = await _dbContext.Set<OutboxMessageEntity>()
            .FirstOrDefaultAsync(x => x.Id == messageId, cancellationToken)
            .ConfigureAwait(false);

        if (entity is null)
        {
            return;
        }

        entity.RetryCount++;
        entity.Error = error;
        entity.NextAttemptOnUtc = nextAttemptOnUtc;
        entity.Status = nextAttemptOnUtc.HasValue ? OutboxStatus.Failed : OutboxStatus.DeadLetter;
        entity.LockToken = null;
        entity.LockedUntilUtc = null;
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
