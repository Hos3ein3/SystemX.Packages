using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemX.Persistence.EfCore.Entities;

namespace SystemX.Persistence.EfCore.Configurations;

/// <summary>
/// EF Core entity configuration for <see cref="InboxMessageEntity"/>.
/// </summary>
public sealed class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessageEntity>
{
    private readonly string _schema;

    /// <summary>
    /// Initializes a new instance of <see cref="InboxMessageConfiguration"/>.
    /// </summary>
    public InboxMessageConfiguration(string schema = PersistenceNames.DefaultSchema)
    {
        _schema = schema;
    }

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<InboxMessageEntity> builder)
    {
        builder.ToTable(PersistenceNames.InboxTable, _schema);
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Type).HasMaxLength(512).IsRequired();
        builder.Property(x => x.Payload).IsRequired();
        builder.Property(x => x.Handler).HasMaxLength(256).IsRequired();
        builder.Property(x => x.Error).HasMaxLength(2000);

        builder.HasIndex(x => new { x.Handler, x.MessageId }).IsUnique();
    }
}
