using System.Collections.Generic;
using System.Text;

namespace SystemX.SharedKernel.Tenancy;

/// <summary>
/// Immutable descriptor of a tenant's identity, isolation model, and configuration.
/// <see cref="ConnectionString"/> is redacted in <see cref="ToString"/> output.
/// </summary>
public sealed record TenantInfo(
    TenantId Id,
    string Name,
    TenancyModel Model,
    string? Identifier = null,
    string? Schema = null,
    string? ConnectionString = null,
    string? DatabaseName = null,
    bool IsActive = true,
    IReadOnlyDictionary<string, string>? Properties = null)
{
    /// <summary>
    /// Prints record members while redacting <see cref="ConnectionString"/> so secrets never appear in logs.
    /// </summary>
    private bool PrintMembers(StringBuilder builder)
    {
        builder.Append(nameof(Id)).Append(" = ").Append(Id);
        builder.Append(", ").Append(nameof(Name)).Append(" = ").Append(Name);
        builder.Append(", ").Append(nameof(Model)).Append(" = ").Append(Model);
        builder.Append(", ").Append(nameof(Identifier)).Append(" = ").Append(Identifier);
        builder.Append(", ").Append(nameof(Schema)).Append(" = ").Append(Schema);
        builder.Append(", ").Append(nameof(ConnectionString)).Append(" = ").Append(ConnectionString is null ? "null" : "***");
        builder.Append(", ").Append(nameof(DatabaseName)).Append(" = ").Append(DatabaseName);
        builder.Append(", ").Append(nameof(IsActive)).Append(" = ").Append(IsActive);
        builder.Append(", ").Append(nameof(Properties)).Append(" = ").Append(Properties);
        return true;
    }
}
