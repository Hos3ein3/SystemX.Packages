using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SystemX.Application.Exceptions;
using SystemX.Persistence.EfCore.DependencyInjection;
using SystemX.Persistence.EfCore.Entities;
using SystemX.Persistence.EfCore.Stores;
using SystemX.Persistence.EfCore.Tests.TestSupport;
using SystemX.Persistence.Errors;
using SystemX.SharedKernel.DependencyInjection;
using SystemX.SharedKernel.Idempotency;
using SystemX.SharedKernel.Ids;
using SystemX.SharedKernel.Messaging;
using SystemX.SharedKernel.Results;
using SystemX.SharedKernel.Time;
using Xunit;

namespace SystemX.Persistence.EfCore.Tests.Stores;

public sealed class EfStoresTests
{
    [Fact]
    public async Task OutboxClaim_InboxDuplicates_Idempotency_And_ConcurrencyMapping_Work()
    {
        using SqliteConnection conn = new("DataSource=:memory:");
        conn.Open();

        FixedClock clock = new(new DateTimeOffset(2026, 6, 1, 12, 0, 0, TimeSpan.Zero));
        ServiceCollection services = new();
        services.AddSingleton<IClock>(clock);
        services.AddSystemX().AddEfCorePersistence<TestDbContext>((_, db) => db.UseSqlite(conn));

        await using ServiceProvider sp = services.BuildServiceProvider();
        TestDbContext db = sp.GetRequiredService<TestDbContext>();
        db.Database.EnsureCreated();

        // 1. Outbox add & claim with lease
        EfOutboxStore outbox = (EfOutboxStore)sp.GetRequiredService<IOutboxStore>();
        Guid msgId = IdGenerator.NewGuid();
        await outbox.AddAsync(new OutboxMessageEntity
        {
            Id = msgId,
            Type = "OrderCreated",
            Payload = "{}",
            OccurredOnUtc = clock.UtcNow,
            Status = OutboxStatus.Pending,
        });
        await db.SaveChangesAsync();

        IReadOnlyList<OutboxMessageEntity> claimed = await outbox.ClaimPendingAsync(10, TimeSpan.FromSeconds(30), "worker-1");
        Assert.Single(claimed);
        Assert.Equal(OutboxStatus.Processing, claimed[0].Status);

        // Second claim while lease is active returns empty
        Assert.Empty(await outbox.ClaimPendingAsync(10, TimeSpan.FromSeconds(30), "worker-2"));

        await outbox.MarkProcessedAsync(msgId, clock.UtcNow);
        Assert.Empty(await outbox.GetPendingAsync(10));

        // 2. Inbox duplicate protection
        IInboxStore inbox = sp.GetRequiredService<IInboxStore>();
        Guid eventId = IdGenerator.NewGuid();
        await inbox.AddAsync(new InboxMessageEntity
        {
            Id = IdGenerator.NewGuid(),
            MessageId = eventId,
            Handler = "OrderHandler",
            Type = "OrderCreated",
            Payload = "{}",
            ReceivedOnUtc = clock.UtcNow,
        });
        Assert.False(await inbox.HasProcessedAsync(eventId, "OrderHandler"));
        await inbox.MarkProcessedAsync(eventId, "OrderHandler", clock.UtcNow);
        Assert.True(await inbox.HasProcessedAsync(eventId, "OrderHandler"));

        // 3. Idempotency store
        IIdempotencyStore idempotency = sp.GetRequiredService<IIdempotencyStore>();
        Assert.True(await idempotency.TryBeginAsync("k-1", "Cmd", "hash-1", clock.UtcNow.AddHours(1)));
        Assert.False(await idempotency.TryBeginAsync("k-1", "Cmd", "hash-1", clock.UtcNow.AddHours(1)));
        await idempotency.CompleteAsync("k-1", IdempotencyStatus.Completed, "{\"ok\":true}");

        IIdempotencyRecord? rec = await idempotency.GetAsync("k-1");
        Assert.NotNull(rec);
        Assert.Equal(IdempotencyStatus.Completed, rec.Status);

        // 4. DbUpdateConcurrencyException maps to Conflict
        IExceptionToErrorMapper mapper = sp.GetRequiredService<IExceptionToErrorMapper>();
        Assert.True(mapper.TryMap(new DbUpdateConcurrencyException("conflict"), out Error? err));
        Assert.Equal(ErrorType.Conflict, err.Type);
        Assert.Equal(PersistenceErrors.ConcurrencyConflict, err.Code);
    }
}
