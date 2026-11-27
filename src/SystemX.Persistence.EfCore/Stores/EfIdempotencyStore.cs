using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.EfCore.Entities;
using SystemX.SharedKernel.Idempotency;
using SystemX.SharedKernel.Time;

namespace SystemX.Persistence.EfCore.Stores;

/// <summary>
/// EF Core implementation of <see cref="IIdempotencyStore"/>.
/// </summary>
public sealed class EfIdempotencyStore : IIdempotencyStore
{
    private readonly DbContext _dbContext;
    private readonly IClock _clock;

    /// <summary>
    /// Initializes a new instance of <see cref="EfIdempotencyStore"/>.
    /// </summary>
    public EfIdempotencyStore(DbContext dbContext, IClock clock)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
    }

    /// <inheritdoc />
    public async ValueTask<bool> TryBeginAsync(
        string key,
        string requestName,
        string requestHash,
        DateTimeOffset expiresOnUtc,
        CancellationToken cancellationToken = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestName);
        ArgumentException.ThrowIfNullOrWhiteSpace(requestHash);

        bool exists = await _dbContext.Set<IdempotencyRecordEntity>()
            .AsNoTracking()
            .AnyAsync(x => x.Key == key, cancellationToken)
            .ConfigureAwait(false);

        if (exists)
        {
            return false;
        }

        IdempotencyRecordEntity entity = new()
        {
            Key = key,
            RequestName = requestName,
            RequestHash = requestHash,
            Status = IdempotencyStatus.InProgress,
            CreatedOnUtc = _clock.UtcNow,
            ExpiresOnUtc = expiresOnUtc,
        };

        await _dbContext.Set<IdempotencyRecordEntity>().AddAsync(entity, cancellationToken).ConfigureAwait(false);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (DbUpdateException)
        {
            _dbContext.Entry(entity).State = EntityState.Detached;
            return false;
        }
    }

    /// <inheritdoc />
    public async ValueTask CompleteAsync(
        string key,
        IdempotencyStatus status,
        string? responsePayload,
        CancellationToken cancellationToken = default)
    {
        IdempotencyRecordEntity? entity = await _dbContext.Set<IdempotencyRecordEntity>()
            .FirstOrDefaultAsync(x => x.Key == key, cancellationToken)
            .ConfigureAwait(false);

        if (entity is null)
        {
            return;
        }

        entity.Status = status;
        entity.ResponsePayload = responsePayload;
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask<IIdempotencyRecord?> GetAsync(string key, CancellationToken cancellationToken = default)
        => await _dbContext.Set<IdempotencyRecordEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Key == key, cancellationToken)
            .ConfigureAwait(false);

    /// <inheritdoc />
    public async ValueTask<int> RemoveExpiredAsync(
        DateTimeOffset utcNow,
        CancellationToken cancellationToken = default)
        => await _dbContext.Set<IdempotencyRecordEntity>()
            .Where(x => x.ExpiresOnUtc <= utcNow)
            .ExecuteDeleteAsync(cancellationToken)
            .ConfigureAwait(false);
}
