using System;
using System.Data.Common;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using SystemX.Persistence.Options;

namespace SystemX.Persistence.EfCore.Interceptors;

/// <summary>
/// <see cref="DbCommandInterceptor"/> that logs commands exceeding
/// <see cref="PersistenceOptions.SlowCommandThreshold"/> without logging SQL parameter values (PII-safe).
/// </summary>
public sealed partial class PersistenceDiagnosticsInterceptor : DbCommandInterceptor
{
    private readonly ILogger<PersistenceDiagnosticsInterceptor> _logger;
    private readonly TimeSpan _threshold;

    /// <summary>
    /// Initializes a new instance of <see cref="PersistenceDiagnosticsInterceptor"/>.
    /// </summary>
    public PersistenceDiagnosticsInterceptor(
        ILogger<PersistenceDiagnosticsInterceptor>? logger = null,
        IOptions<PersistenceOptions>? options = null)
    {
        _logger = logger ?? NullLogger<PersistenceDiagnosticsInterceptor>.Instance;
        _threshold = options?.Value.SlowCommandThreshold ?? TimeSpan.FromMilliseconds(500);
    }

    [LoggerMessage(
        EventId = 2101,
        Level = LogLevel.Warning,
        Message = "Slow database command ({DurationMs:F1} ms >= {ThresholdMs:F1} ms): {CommandText}")]
    private static partial void LogSlowCommand(
        ILogger logger,
        double durationMs,
        double thresholdMs,
        string commandText);

    /// <inheritdoc />
    public override DbDataReader ReaderExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result)
    {
        CheckDuration(command, eventData.Duration);
        return base.ReaderExecuted(command, eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<DbDataReader> ReaderExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        DbDataReader result,
        CancellationToken cancellationToken = default)
    {
        CheckDuration(command, eventData.Duration);
        return base.ReaderExecutedAsync(command, eventData, result, cancellationToken);
    }

    /// <inheritdoc />
    public override int NonQueryExecuted(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result)
    {
        CheckDuration(command, eventData.Duration);
        return base.NonQueryExecuted(command, eventData, result);
    }

    /// <inheritdoc />
    public override ValueTask<int> NonQueryExecutedAsync(
        DbCommand command,
        CommandExecutedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        CheckDuration(command, eventData.Duration);
        return base.NonQueryExecutedAsync(command, eventData, result, cancellationToken);
    }

    private void CheckDuration(DbCommand command, TimeSpan duration)
    {
        if (duration >= _threshold)
        {
            LogSlowCommand(_logger, duration.TotalMilliseconds, _threshold.TotalMilliseconds, command.CommandText);
        }
    }
}
