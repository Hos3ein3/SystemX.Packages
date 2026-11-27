using System;
using Microsoft.EntityFrameworkCore;
using SystemX.Persistence.EfCore.Configurations;

namespace SystemX.Persistence.EfCore.Extensions;

/// <summary>
/// ModelBuilder extensions for applying SystemX Outbox, Inbox, and Idempotency table configurations.
/// </summary>
public static class InfrastructureModelBuilderExtensions
{
    /// <summary>Applies the <see cref="OutboxMessageConfiguration"/>.</summary>
    public static ModelBuilder ConfigureOutbox(
        this ModelBuilder modelBuilder,
        string schema = PersistenceNames.DefaultSchema)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration(schema));
        return modelBuilder;
    }

    /// <summary>Applies the <see cref="InboxMessageConfiguration"/>.</summary>
    public static ModelBuilder ConfigureInbox(
        this ModelBuilder modelBuilder,
        string schema = PersistenceNames.DefaultSchema)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfiguration(new InboxMessageConfiguration(schema));
        return modelBuilder;
    }

    /// <summary>Applies the <see cref="IdempotencyRecordConfiguration"/>.</summary>
    public static ModelBuilder ConfigureIdempotency(
        this ModelBuilder modelBuilder,
        string schema = PersistenceNames.DefaultSchema)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.ApplyConfiguration(new IdempotencyRecordConfiguration(schema));
        return modelBuilder;
    }
}
