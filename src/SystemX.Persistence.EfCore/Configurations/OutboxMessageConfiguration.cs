using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemX.Persistence.EfCore.Entities;

namespace SystemX.Persistence.EfCore.Configurations;

/// <summary>
/// EF Core entity configuration for <see cref="OutboxMessageEntity"/>.
/// </summary>
public sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessageEntity>
{
    private readonly string _schema;

    /// <summary>
    /// Initializes a new instance of <see cref="OutboxMessageConfiguration"/>.
    /// </summary>
    public OutboxMessageConfiguration(string schema = PersistenceNames.DefaultSchema)
    {
        _schema = schema;
    }

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<OutboxMessageEntity> builder)
    {
        builder.ToTable(PersistenceNames.OutboxTable, _schema);
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).HasMaxLength(512).IsRequired();
        builder.Property(x => x.Payload).IsRequired();
        builder.Property(x => x.Error).HasMaxLength(2000);
        builder.Property(x => x.CorrelationId).HasMaxLength(128);
        builder.Property(x => x.CausationId).HasMaxLength(128);
        builder.Property(x => x.TraceId).HasMaxLength(128);
        builder.Property(x => x.TenantId).HasMaxLength(128);
        builder.Property(x => x.LockToken).HasMaxLength(128);
        builder.Property(x => x.ConcurrencyToken).HasMaxLength(64).IsConcurrencyToken().IsRequired();

        builder.HasIndex(x => new { x.Status, x.NextAttemptOnUtc });
    }
}
