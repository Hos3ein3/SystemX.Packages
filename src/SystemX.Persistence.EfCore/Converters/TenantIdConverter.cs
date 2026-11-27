using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using SystemX.SharedKernel.Tenancy;

namespace SystemX.Persistence.EfCore.Converters;

/// <summary>
/// EF Core <see cref="ValueConverter{TModel, TProvider}"/> for <see cref="TenantId"/>.
/// </summary>
public sealed class TenantIdConverter : ValueConverter<TenantId, string>
{
    /// <summary>
    /// Initializes a new instance of <see cref="TenantIdConverter"/>.
    /// </summary>
    public TenantIdConverter()
        : base(
            id => id.Value,
            value => string.IsNullOrWhiteSpace(value) ? TenantId.Empty : new TenantId(value))
    {
    }
}
