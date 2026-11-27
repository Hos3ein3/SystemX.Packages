using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace SystemX.SharedKernel.Diagnostics;

/// <summary>
/// Shared <see cref="System.Diagnostics.ActivitySource"/>, <see cref="System.Diagnostics.Metrics.Meter"/>,
/// and standard tag name constants for SystemX instrumentation.
/// </summary>
public static class SystemXDiagnostics
{
    /// <summary>
    /// The name of the shared <see cref="System.Diagnostics.ActivitySource"/>.
    /// </summary>
    public const string ActivitySourceName = "SystemX.SharedKernel";

    /// <summary>
    /// The name of the shared <see cref="System.Diagnostics.Metrics.Meter"/>.
    /// </summary>
    public const string MeterName = "SystemX.SharedKernel";

    /// <summary>
    /// Standard tag key for the tenant identifier.
    /// </summary>
    public const string TenantIdTag = "tenant.id";

    /// <summary>
    /// Standard tag key for the correlation identifier.
    /// </summary>
    public const string CorrelationIdTag = "correlation.id";

    /// <summary>
    /// Standard tag key for the message or event type name.
    /// </summary>
    public const string MessageTypeTag = "message.type";

    /// <summary>
    /// Shared <see cref="System.Diagnostics.ActivitySource"/> instance.
    /// </summary>
    public static readonly ActivitySource ActivitySource = new(ActivitySourceName);

    /// <summary>
    /// Shared <see cref="System.Diagnostics.Metrics.Meter"/> instance.
    /// </summary>
    public static readonly Meter Meter = new(MeterName);
}
