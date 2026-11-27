using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.EfCore.Entities;
using SystemX.SharedKernel.Messaging;

namespace SystemX.Persistence.EfCore.Stores;

/// <summary>
/// EF Core implementation of <see cref="IInboxStore"/>.
/// </summary>
public sealed class EfInboxStore : IInboxStore
{
    private readonly DbContext _dbContext;

    /// <summary>
    /// Initializes a new instance of <see cref="EfInboxStore"/>.
    /// </summary>
    public EfInboxStore(DbContext dbContext)
    {
        _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
    }

    /// <inheritdoc />
    public async ValueTask<bool> HasProcessedAsync(
        Guid messageId,
        string handler,
        CancellationToken cancellationToken = default)
    {
        return await _dbContext.Set<InboxMessageEntity>()
            .AsNoTracking()
            .AnyAsync(
                x => x.MessageId == messageId && x.Handler == handler && x.ProcessedOnUtc != null,
                cancellationToken)
            .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask AddAsync(IInboxMessage message, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(message);

        InboxMessageEntity entity = message as InboxMessageEntity ?? new InboxMessageEntity
        {
            Id = message.Id,
            MessageId = message.MessageId,
            Type = message.Type,
            Payload = message.Payload,
            Handler = message.Handler,
            ReceivedOnUtc = message.ReceivedOnUtc,
            ProcessedOnUtc = message.ProcessedOnUtc,
            Error = message.Error,
        };

        await _dbContext.Set<InboxMessageEntity>().AddAsync(entity, cancellationToken).ConfigureAwait(false);
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    /// <inheritdoc />
    public async ValueTask MarkProcessedAsync(
        Guid messageId,
        string handler,
        DateTimeOffset processedOnUtc,
        string? error = null,
        CancellationToken cancellationToken = default)
    {
        InboxMessageEntity? entity = await _dbContext.Set<InboxMessageEntity>()
            .FirstOrDefaultAsync(x => x.MessageId == messageId && x.Handler == handler, cancellationToken)
            .ConfigureAwait(false);

        if (entity is null)
        {
            return;
        }

        entity.ProcessedOnUtc = processedOnUtc;
        entity.Error = error;
        await _dbContext.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
