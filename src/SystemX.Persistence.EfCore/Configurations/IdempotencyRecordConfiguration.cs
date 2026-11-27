using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SystemX.Persistence.EfCore.Entities;

namespace SystemX.Persistence.EfCore.Configurations;

/// <summary>
/// EF Core entity configuration for <see cref="IdempotencyRecordEntity"/>.
/// </summary>
public sealed class IdempotencyRecordConfiguration : IEntityTypeConfiguration<IdempotencyRecordEntity>
{
    private readonly string _schema;

    /// <summary>
    /// Initializes a new instance of <see cref="IdempotencyRecordConfiguration"/>.
    /// </summary>
    public IdempotencyRecordConfiguration(string schema = PersistenceNames.DefaultSchema)
    {
        _schema = schema;
    }

    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<IdempotencyRecordEntity> builder)
    {
        builder.ToTable(PersistenceNames.IdempotencyTable, _schema);
        builder.HasKey(x => x.Key);

        builder.Property(x => x.Key).HasMaxLength(256).IsRequired();
        builder.Property(x => x.RequestName).HasMaxLength(256).IsRequired();
        builder.Property(x => x.RequestHash).HasMaxLength(128).IsRequired();

        builder.HasIndex(x => x.ExpiresOnUtc);
    }
}
